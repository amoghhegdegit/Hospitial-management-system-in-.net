using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;
using HospitalManagement.Services;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    [AllowAnonymous]
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAppointmentService _appointmentService;
        private readonly INotificationService _notificationService;

        public AppointmentController(ApplicationDbContext context, IAppointmentService appointmentService, INotificationService notificationService)
        {
            _context = context;
            _appointmentService = appointmentService;
            _notificationService = notificationService;
        }

        // GET: Appointment
        public async Task<IActionResult> Index(string searchString, string statusFilter, DateTime? dateFilter)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["StatusFilter"] = statusFilter;
            ViewData["DateFilter"] = dateFilter;

            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                appointments = appointments.Where(a => a.Patient.LastName.Contains(searchString)
                                                || a.Patient.FirstName.Contains(searchString)
                                                || a.Doctor.LastName.Contains(searchString)
                                                || a.Doctor.FirstName.Contains(searchString)
                                                || a.Reason.Contains(searchString));
            }

            if (!String.IsNullOrEmpty(statusFilter))
            {
                if (Enum.TryParse<AppointmentStatus>(statusFilter, out var status))
                {
                    appointments = appointments.Where(a => a.Status == status);
                }
            }

            if (dateFilter.HasValue)
            {
                appointments = appointments.Where(a => a.AppointmentDate.Date == dateFilter.Value.Date);
            }

            appointments = appointments.OrderBy(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime);

            return View(await appointments.ToListAsync());
        }

        // GET: Appointment/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // GET: Appointment/Create
        public IActionResult Create()
        {
            ViewData["PatientId"] = new SelectList(_context.Patients.OrderBy(p => p.LastName), "Id", "FullName");
            ViewData["DoctorId"] = new SelectList(_context.Doctors.Include(d => d.Department).OrderBy(d => d.LastName), "Id", "FullNameWithDepartment");
            return View();
        }

        // GET: Available time slots for a doctor on a specific date
        [HttpGet]
        public async Task<IActionResult> GetAvailableTimeSlots(int doctorId, DateTime date)
        {
            if (doctorId <= 0 || date == default)
            {
                return Json(new { success = false, message = "Invalid doctor or date" });
            }

            try
            {
                var timeSlots = await _appointmentService.GetAvailableTimeSlotsAsync(doctorId, date);
                return Json(new { 
                    success = true, 
                    timeSlots = timeSlots.Select(ts => new {
                        startTime = ts.StartTime.ToString(@"hh\:mm"),
                        endTime = ts.EndTime.ToString(@"hh\:mm"),
                        displayTime = ts.DisplayTime,
                        isAvailable = ts.IsAvailable
                    })
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error retrieving time slots" });
            }
        }

        // POST: Appointment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientId,DoctorId,AppointmentDate,AppointmentTime,Reason,Notes,AppointmentType,Duration")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                // Set default duration if not provided
                if (appointment.Duration <= 0)
                    appointment.Duration = 30;

                // Check if the time slot is available using the appointment service
                var isAvailable = await _appointmentService.IsTimeSlotAvailableAsync(
                    appointment.DoctorId, 
                    appointment.AppointmentDate, 
                    appointment.AppointmentTime, 
                    appointment.Duration);

                if (!isAvailable)
                {
                    ModelState.AddModelError("", "The selected time slot is not available. Please choose a different time.");
                    ViewData["PatientId"] = new SelectList(_context.Patients.OrderBy(p => p.LastName), "Id", "FullName", appointment.PatientId);
                    ViewData["DoctorId"] = new SelectList(_context.Doctors.Include(d => d.Department).OrderBy(d => d.LastName), "Id", "FullNameWithDepartment", appointment.DoctorId);
                    return View(appointment);
                }

                appointment.Status = AppointmentStatus.Scheduled;
                appointment.CreatedDate = DateTime.Now;
                appointment.UpdatedDate = DateTime.Now;

                _context.Add(appointment);
                await _context.SaveChangesAsync();
                
                // Load related entities for notification
                await _context.Entry(appointment)
                    .Reference(a => a.Patient)
                    .LoadAsync();
                await _context.Entry(appointment)
                    .Reference(a => a.Doctor)
                    .LoadAsync();
                
                // Send real-time notification
                await _notificationService.NotifyAppointmentChangeAsync("Created", appointment);
                
                TempData["SuccessMessage"] = "Appointment created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["PatientId"] = new SelectList(_context.Patients.OrderBy(p => p.LastName), "Id", "FullName", appointment.PatientId);
            ViewData["DoctorId"] = new SelectList(_context.Doctors.Include(d => d.Department).OrderBy(d => d.LastName), "Id", "FullNameWithDepartment", appointment.DoctorId);
            return View(appointment);
        }

        // GET: Appointment/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            ViewData["PatientId"] = new SelectList(_context.Patients.OrderBy(p => p.LastName), "Id", "FullName", appointment.PatientId);
            ViewData["DoctorId"] = new SelectList(_context.Doctors.Include(d => d.Department).OrderBy(d => d.LastName), "Id", "FullNameWithDepartment", appointment.DoctorId);
            return View(appointment);
        }

        // POST: Appointment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,DoctorId,AppointmentDate,AppointmentTime,Reason,Notes,Diagnosis,Treatment,Prescription,Status,CreatedDate,AppointmentType")] Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if doctor is available at the requested time (excluding current appointment)
                    var conflictingAppointment = await _context.Appointments
                        .FirstOrDefaultAsync(a => a.DoctorId == appointment.DoctorId
                                               && a.AppointmentDate == appointment.AppointmentDate
                                               && a.AppointmentTime == appointment.AppointmentTime
                                               && a.Status != AppointmentStatus.Cancelled
                                               && a.Id != appointment.Id);

                    if (conflictingAppointment != null)
                    {
                        ModelState.AddModelError("", "Doctor is not available at the selected date and time.");
                        ViewData["PatientId"] = new SelectList(_context.Patients.OrderBy(p => p.LastName), "Id", "FullName", appointment.PatientId);
                        ViewData["DoctorId"] = new SelectList(_context.Doctors.Include(d => d.Department).OrderBy(d => d.LastName), "Id", "FullNameWithDepartment", appointment.DoctorId);
                        return View(appointment);
                    }

                    appointment.UpdatedDate = DateTime.Now;
                    _context.Update(appointment);
                    await _context.SaveChangesAsync();
                    
                    // Load related entities for notification
                    await _context.Entry(appointment)
                        .Reference(a => a.Patient)
                        .LoadAsync();
                    await _context.Entry(appointment)
                        .Reference(a => a.Doctor)
                        .LoadAsync();
                    
                    // Send real-time notification
                    await _notificationService.NotifyAppointmentChangeAsync("Updated", appointment);
                    
                    TempData["SuccessMessage"] = "Appointment updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppointmentExists(appointment.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["PatientId"] = new SelectList(_context.Patients.OrderBy(p => p.LastName), "Id", "FullName", appointment.PatientId);
            ViewData["DoctorId"] = new SelectList(_context.Doctors.Include(d => d.Department).OrderBy(d => d.LastName), "Id", "FullNameWithDepartment", appointment.DoctorId);
            return View(appointment);
        }

        // GET: Appointment/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // POST: Appointment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);
                
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                
                // Send real-time notification
                await _notificationService.NotifyAppointmentChangeAsync("Deleted", appointment);
                
                TempData["SuccessMessage"] = "Appointment deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Appointment/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);
                
            if (appointment != null)
            {
                appointment.Status = status;
                appointment.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                
                // Send real-time notification
                await _notificationService.NotifyAppointmentChangeAsync($"Status Changed to {status}", appointment);
                
                TempData["SuccessMessage"] = $"Appointment status updated to {status}.";
            }

            return RedirectToAction(nameof(Details), new { id = id });
        }

        private bool AppointmentExists(int id)
        {
            return _context.Appointments.Any(e => e.Id == id);
        }

        // GET: Appointment/Calendar
        public IActionResult Calendar()
        {
            return View();
        }

        // API: Get appointments for calendar
        [HttpGet]
        public async Task<IActionResult> GetAppointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Select(a => new {
                    id = a.Id,
                    patientId = a.PatientId,
                    doctorId = a.DoctorId,
                    patientName = a.Patient.FirstName + " " + a.Patient.LastName,
                    doctorName = "Dr. " + a.Doctor.FirstName + " " + a.Doctor.LastName,
                    appointmentDate = a.AppointmentDate,
                    type = a.Type.ToString(),
                    reason = a.Reason,
                    status = a.Status.ToString()
                })
                .ToListAsync();

            return Json(appointments);
        }

        // API: Update appointment date/time
        [HttpPost]
        public async Task<IActionResult> UpdateDateTime(int id, [FromBody] UpdateDateTimeRequest request)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.AppointmentDate = request.AppointmentDate;
            appointment.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            // Send real-time notification
            await _notificationService.NotifyAppointmentChangeAsync("Updated", appointment);

            return Ok();
        }

        public class UpdateDateTimeRequest
        {
            public DateTime AppointmentDate { get; set; }
        }
    }
}