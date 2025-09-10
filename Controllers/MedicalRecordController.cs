using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    [Authorize]
    public class MedicalRecordController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MedicalRecordController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MedicalRecord
        public async Task<IActionResult> Index(string searchString, int? patientId, int? doctorId, DateTime? fromDate, DateTime? toDate)
        {
            var medicalRecords = _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .ThenInclude(d => d.Department)
                .Include(m => m.Appointment)
                .Include(m => m.Prescriptions)
                .Include(m => m.LabResults)
                .Where(m => m.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                medicalRecords = medicalRecords.Where(m => 
                    m.Patient.FirstName.Contains(searchString) ||
                    m.Patient.LastName.Contains(searchString) ||
                    m.Doctor.FirstName.Contains(searchString) ||
                    m.Doctor.LastName.Contains(searchString) ||
                    m.ChiefComplaint.Contains(searchString) ||
                    m.Diagnosis.Contains(searchString));
            }

            if (patientId.HasValue)
            {
                medicalRecords = medicalRecords.Where(m => m.PatientId == patientId.Value);
            }

            if (doctorId.HasValue)
            {
                medicalRecords = medicalRecords.Where(m => m.DoctorId == doctorId.Value);
            }

            if (fromDate.HasValue)
            {
                medicalRecords = medicalRecords.Where(m => m.VisitDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                medicalRecords = medicalRecords.Where(m => m.VisitDate <= toDate.Value);
            }

            var records = await medicalRecords
                .OrderByDescending(m => m.VisitDate)
                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", patientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", doctorId);
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(records);
        }

        // GET: MedicalRecord/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalRecord = await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .ThenInclude(d => d.Department)
                .Include(m => m.Appointment)
                .Include(m => m.Prescriptions)
                .Include(m => m.LabResults)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

            if (medicalRecord == null)
            {
                return NotFound();
            }

            return View(medicalRecord);
        }

        // GET: MedicalRecord/Create
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create(int? patientId, int? appointmentId)
        {
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", patientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName");
            ViewBag.AppointmentId = new SelectList(await _context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Where(a => a.Status == AppointmentStatus.Confirmed || a.Status == AppointmentStatus.Completed).ToListAsync(), "Id", "AppointmentDetails", appointmentId);
            
            var model = new MedicalRecord
            {
                VisitDate = DateTime.Now,
                PatientId = patientId ?? 0,
                AppointmentId = appointmentId
            };
            
            return View(model);
        }

        // POST: MedicalRecord/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create([Bind("PatientId,DoctorId,AppointmentId,VisitDate,ChiefComplaint,PresentIllnessHistory,PhysicalExamination,VitalSigns,Diagnosis,Treatment,Prescription,LabTests,Imaging,FollowUpInstructions,NextVisitDate,Notes")] MedicalRecord medicalRecord)
        {
            if (ModelState.IsValid)
            {
                medicalRecord.CreatedDate = DateTime.Now;
                medicalRecord.IsActive = true;
                
                _context.Add(medicalRecord);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Medical record created successfully.";
                return RedirectToAction(nameof(Details), new { id = medicalRecord.Id });
            }
            
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", medicalRecord.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", medicalRecord.DoctorId);
            ViewBag.AppointmentId = new SelectList(await _context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Where(a => a.Status == AppointmentStatus.Confirmed || a.Status == AppointmentStatus.Completed).ToListAsync(), "Id", "AppointmentDetails", medicalRecord.AppointmentId);
            
            return View(medicalRecord);
        }

        // GET: MedicalRecord/Edit/5
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalRecord = await _context.MedicalRecords.FindAsync(id);
            if (medicalRecord == null || !medicalRecord.IsActive)
            {
                return NotFound();
            }
            
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", medicalRecord.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", medicalRecord.DoctorId);
            ViewBag.AppointmentId = new SelectList(await _context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Where(a => a.Status == AppointmentStatus.Confirmed || a.Status == AppointmentStatus.Completed).ToListAsync(), "Id", "AppointmentDetails", medicalRecord.AppointmentId);
            
            return View(medicalRecord);
        }

        // POST: MedicalRecord/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,DoctorId,AppointmentId,VisitDate,ChiefComplaint,PresentIllnessHistory,PhysicalExamination,VitalSigns,Diagnosis,Treatment,Prescription,LabTests,Imaging,FollowUpInstructions,NextVisitDate,Notes,CreatedDate")] MedicalRecord medicalRecord)
        {
            if (id != medicalRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    medicalRecord.UpdatedDate = DateTime.Now;
                    medicalRecord.IsActive = true;
                    
                    _context.Update(medicalRecord);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Medical record updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicalRecordExists(medicalRecord.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details), new { id = medicalRecord.Id });
            }
            
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", medicalRecord.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", medicalRecord.DoctorId);
            ViewBag.AppointmentId = new SelectList(await _context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Where(a => a.Status == AppointmentStatus.Confirmed || a.Status == AppointmentStatus.Completed).ToListAsync(), "Id", "AppointmentDetails", medicalRecord.AppointmentId);
            
            return View(medicalRecord);
        }

        // GET: MedicalRecord/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalRecord = await _context.MedicalRecords
                .Include(m => m.Patient)
                .Include(m => m.Doctor)
                .ThenInclude(d => d.Department)
                .Include(m => m.Appointment)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

            if (medicalRecord == null)
            {
                return NotFound();
            }

            return View(medicalRecord);
        }

        // POST: MedicalRecord/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicalRecord = await _context.MedicalRecords.FindAsync(id);
            if (medicalRecord != null)
            {
                medicalRecord.IsActive = false;
                medicalRecord.UpdatedDate = DateTime.Now;
                _context.Update(medicalRecord);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Medical record deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Patient Medical History
        public async Task<IActionResult> PatientHistory(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return NotFound();
            }

            var medicalRecords = await _context.MedicalRecords
                .Include(m => m.Doctor)
                .ThenInclude(d => d.Department)
                .Include(m => m.Prescriptions)
                .Include(m => m.LabResults)
                .Where(m => m.PatientId == patientId && m.IsActive)
                .OrderByDescending(m => m.VisitDate)
                .ToListAsync();

            ViewBag.Patient = patient;
            return View(medicalRecords);
        }

        private bool MedicalRecordExists(int id)
        {
            return _context.MedicalRecords.Any(e => e.Id == id && e.IsActive);
        }
    }
}