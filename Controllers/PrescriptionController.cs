using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    [Authorize]
    public class PrescriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PrescriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Prescription
        public async Task<IActionResult> Index(string searchString, int? patientId, int? doctorId, bool? isActive, bool? isCompleted)
        {
            var prescriptions = _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .ThenInclude(d => d.Department)
                .Include(p => p.MedicalRecord)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                prescriptions = prescriptions.Where(p => 
                    p.Patient.FirstName.Contains(searchString) ||
                    p.Patient.LastName.Contains(searchString) ||
                    p.Doctor.FirstName.Contains(searchString) ||
                    p.Doctor.LastName.Contains(searchString) ||
                    p.MedicationName.Contains(searchString));
            }

            if (patientId.HasValue)
            {
                prescriptions = prescriptions.Where(p => p.PatientId == patientId.Value);
            }

            if (doctorId.HasValue)
            {
                prescriptions = prescriptions.Where(p => p.DoctorId == doctorId.Value);
            }

            if (isActive.HasValue)
            {
                prescriptions = prescriptions.Where(p => p.IsActive == isActive.Value);
            }

            if (isCompleted.HasValue)
            {
                prescriptions = prescriptions.Where(p => p.IsCompleted == isCompleted.Value);
            }

            var prescriptionList = await prescriptions
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", patientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", doctorId);
            ViewBag.IsActive = isActive;
            ViewBag.IsCompleted = isCompleted;

            return View(prescriptionList);
        }

        // GET: Prescription/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prescription = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .ThenInclude(d => d.Department)
                .Include(p => p.MedicalRecord)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescription == null)
            {
                return NotFound();
            }

            return View(prescription);
        }

        // GET: Prescription/Create
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create(int? medicalRecordId, int? patientId)
        {
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", medicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", patientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName");
            
            var model = new Prescription
            {
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(7),
                MedicalRecordId = medicalRecordId ?? 0,
                PatientId = patientId ?? 0,
                Duration = 7,
                DurationUnit = "days"
            };
            
            return View(model);
        }

        // POST: Prescription/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create([Bind("MedicalRecordId,PatientId,DoctorId,MedicationName,Dosage,Frequency,Duration,DurationUnit,Instructions,Route,StartDate,EndDate,Notes")] Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                prescription.CreatedDate = DateTime.Now;
                prescription.IsActive = true;
                prescription.IsCompleted = false;
                
                _context.Add(prescription);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Prescription created successfully.";
                return RedirectToAction(nameof(Details), new { id = prescription.Id });
            }
            
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", prescription.MedicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", prescription.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", prescription.DoctorId);
            
            return View(prescription);
        }

        // GET: Prescription/Edit/5
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null)
            {
                return NotFound();
            }
            
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", prescription.MedicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", prescription.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", prescription.DoctorId);
            
            return View(prescription);
        }

        // POST: Prescription/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MedicalRecordId,PatientId,DoctorId,MedicationName,Dosage,Frequency,Duration,DurationUnit,Instructions,Route,StartDate,EndDate,IsActive,IsCompleted,Notes,CreatedDate")] Prescription prescription)
        {
            if (id != prescription.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    prescription.UpdatedDate = DateTime.Now;
                    
                    _context.Update(prescription);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Prescription updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PrescriptionExists(prescription.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details), new { id = prescription.Id });
            }
            
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", prescription.MedicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", prescription.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", prescription.DoctorId);
            
            return View(prescription);
        }

        // POST: Mark prescription as completed
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor,Receptionist")]
        public async Task<IActionResult> MarkCompleted(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription != null)
            {
                prescription.IsCompleted = true;
                prescription.UpdatedDate = DateTime.Now;
                
                _context.Update(prescription);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Prescription marked as completed.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Patient Prescriptions
        public async Task<IActionResult> PatientPrescriptions(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return NotFound();
            }

            var prescriptions = await _context.Prescriptions
                .Include(p => p.Doctor)
                .ThenInclude(d => d.Department)
                .Include(p => p.MedicalRecord)
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();

            ViewBag.Patient = patient;
            return View(prescriptions);
        }

        private bool PrescriptionExists(int id)
        {
            return _context.Prescriptions.Any(e => e.Id == id);
        }
    }
}