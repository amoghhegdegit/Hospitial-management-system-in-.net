using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    [Authorize]
    public class LabResultController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LabResultController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: LabResult
        public async Task<IActionResult> Index(string searchString, int? patientId, int? doctorId, string status, bool? isCritical)
        {
            var labResults = _context.LabResults
                .Include(l => l.Patient)
                .Include(l => l.Doctor)
                .ThenInclude(d => d.Department)
                .Include(l => l.MedicalRecord)
                .Where(l => l.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                labResults = labResults.Where(l => 
                    l.Patient.FirstName.Contains(searchString) ||
                    l.Patient.LastName.Contains(searchString) ||
                    l.Doctor.FirstName.Contains(searchString) ||
                    l.Doctor.LastName.Contains(searchString) ||
                    l.TestName.Contains(searchString) ||
                    l.TestCode.Contains(searchString));
            }

            if (patientId.HasValue)
            {
                labResults = labResults.Where(l => l.PatientId == patientId.Value);
            }

            if (doctorId.HasValue)
            {
                labResults = labResults.Where(l => l.DoctorId == doctorId.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                labResults = labResults.Where(l => l.Status == status);
            }

            if (isCritical.HasValue)
            {
                labResults = labResults.Where(l => l.IsCritical == isCritical.Value);
            }

            var labResultList = await labResults
                .OrderByDescending(l => l.OrderDate)
                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", patientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", doctorId);
            ViewBag.Status = new SelectList(new[] { "Pending", "Completed", "Cancelled" }, status);
            ViewBag.IsCritical = isCritical;

            return View(labResultList);
        }

        // GET: LabResult/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var labResult = await _context.LabResults
                .Include(l => l.Patient)
                .Include(l => l.Doctor)
                .ThenInclude(d => d.Department)
                .Include(l => l.MedicalRecord)
                .FirstOrDefaultAsync(l => l.Id == id && l.IsActive);

            if (labResult == null)
            {
                return NotFound();
            }

            return View(labResult);
        }

        // GET: LabResult/Create
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create(int? medicalRecordId, int? patientId)
        {
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", medicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", patientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName");
            ViewBag.StatusList = new SelectList(new[] { "Pending", "Completed", "Cancelled" }, "Pending");
            ViewBag.AbnormalFlagList = new SelectList(new[] { "Normal", "High", "Low", "Critical" }, "Normal");
            
            var model = new LabResult
            {
                OrderDate = DateTime.Now,
                MedicalRecordId = medicalRecordId ?? 0,
                PatientId = patientId ?? 0,
                Status = "Pending"
            };
            
            return View(model);
        }

        // POST: LabResult/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create([Bind("MedicalRecordId,PatientId,DoctorId,TestName,TestCode,TestCategory,Result,Unit,ReferenceRange,Status,AbnormalFlag,OrderDate,CollectionDate,ResultDate,Laboratory,Technician,Comments,Notes,IsCritical")] LabResult labResult)
        {
            if (ModelState.IsValid)
            {
                labResult.CreatedDate = DateTime.Now;
                labResult.IsActive = true;
                
                _context.Add(labResult);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Lab test ordered successfully.";
                return RedirectToAction(nameof(Details), new { id = labResult.Id });
            }
            
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", labResult.MedicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", labResult.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", labResult.DoctorId);
            ViewBag.StatusList = new SelectList(new[] { "Pending", "Completed", "Cancelled" }, labResult.Status);
            ViewBag.AbnormalFlagList = new SelectList(new[] { "Normal", "High", "Low", "Critical" }, labResult.AbnormalFlag);
            
            return View(labResult);
        }

        // GET: LabResult/Edit/5
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var labResult = await _context.LabResults.FindAsync(id);
            if (labResult == null || !labResult.IsActive)
            {
                return NotFound();
            }
            
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", labResult.MedicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", labResult.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", labResult.DoctorId);
            ViewBag.StatusList = new SelectList(new[] { "Pending", "Completed", "Cancelled" }, labResult.Status);
            ViewBag.AbnormalFlagList = new SelectList(new[] { "Normal", "High", "Low", "Critical" }, labResult.AbnormalFlag);
            
            return View(labResult);
        }

        // POST: LabResult/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MedicalRecordId,PatientId,DoctorId,TestName,TestCode,TestCategory,Result,Unit,ReferenceRange,Status,AbnormalFlag,OrderDate,CollectionDate,ResultDate,Laboratory,Technician,Comments,Notes,IsActive,IsCritical,CreatedDate")] LabResult labResult)
        {
            if (id != labResult.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    labResult.UpdatedDate = DateTime.Now;
                    
                    _context.Update(labResult);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Lab result updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LabResultExists(labResult.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details), new { id = labResult.Id });
            }
            
            ViewBag.MedicalRecordId = new SelectList(await _context.MedicalRecords.Include(m => m.Patient).Where(m => m.IsActive).ToListAsync(), "Id", "ChiefComplaint", labResult.MedicalRecordId);
            ViewBag.PatientId = new SelectList(await _context.Patients.Where(p => p.IsActive).ToListAsync(), "Id", "FullName", labResult.PatientId);
            ViewBag.DoctorId = new SelectList(await _context.Doctors.Include(d => d.Department).Where(d => d.IsActive).ToListAsync(), "Id", "FullName", labResult.DoctorId);
            ViewBag.StatusList = new SelectList(new[] { "Pending", "Completed", "Cancelled" }, labResult.Status);
            ViewBag.AbnormalFlagList = new SelectList(new[] { "Normal", "High", "Low", "Critical" }, labResult.AbnormalFlag);
            
            return View(labResult);
        }

        // POST: Update lab result status
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> UpdateStatus(int id, string status, string result, DateTime? resultDate)
        {
            var labResult = await _context.LabResults.FindAsync(id);
            if (labResult != null)
            {
                labResult.Status = status;
                if (!string.IsNullOrEmpty(result))
                {
                    labResult.Result = result;
                }
                if (resultDate.HasValue)
                {
                    labResult.ResultDate = resultDate.Value;
                }
                labResult.UpdatedDate = DateTime.Now;
                
                _context.Update(labResult);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Lab result status updated successfully.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Patient Lab Results
        public async Task<IActionResult> PatientLabResults(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return NotFound();
            }

            var labResults = await _context.LabResults
                .Include(l => l.Doctor)
                .ThenInclude(d => d.Department)
                .Include(l => l.MedicalRecord)
                .Where(l => l.PatientId == patientId && l.IsActive)
                .OrderByDescending(l => l.OrderDate)
                .ToListAsync();

            ViewBag.Patient = patient;
            return View(labResults);
        }

        // GET: Critical Results
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> CriticalResults()
        {
            var criticalResults = await _context.LabResults
                .Include(l => l.Patient)
                .Include(l => l.Doctor)
                .ThenInclude(d => d.Department)
                .Where(l => l.IsCritical && l.IsActive && l.Status == "Completed")
                .OrderByDescending(l => l.ResultDate)
                .ToListAsync();

            return View(criticalResults);
        }

        private bool LabResultExists(int id)
        {
            return _context.LabResults.Any(e => e.Id == id && e.IsActive);
        }
    }
}