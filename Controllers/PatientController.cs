using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using HospitalManagement.Services;

namespace HospitalManagement.Controllers
{
    [AllowAnonymous]
    public class PatientController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly INotificationService _notificationService;

        public PatientController(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager, INotificationService notificationService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _notificationService = notificationService;
        }

        // GET: Patient
        public async Task<IActionResult> Index(string searchString, string sortOrder)
        {
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["CurrentFilter"] = searchString;

            var patients = from p in _context.Patients
                          select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p => p.LastName.Contains(searchString)
                                       || p.FirstName.Contains(searchString)
                                       || p.Email.Contains(searchString)
                                       || p.Phone.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    patients = patients.OrderByDescending(p => p.LastName);
                    break;
                case "Date":
                    patients = patients.OrderBy(p => p.DateOfBirth);
                    break;
                case "date_desc":
                    patients = patients.OrderByDescending(p => p.DateOfBirth);
                    break;
                default:
                    patients = patients.OrderBy(p => p.LastName);
                    break;
            }

            return View(await patients.AsNoTracking().ToListAsync());
        }

        // GET: Patient/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // GET: Patient/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: Patient/Register (Public registration)
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Patient/Register (Public registration)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Register([Bind("FirstName,LastName,Email,Phone,DateOfBirth,Gender,Address,EmergencyContactName,EmergencyContactRelation,EmergencyContactPhone,BloodType,Allergies,MedicalHistory,CurrentMedications")] Patient patient, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Passwords do not match.");
            }

            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                ModelState.AddModelError("password", "Password must be at least 6 characters long.");
            }

            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Email == patient.Email);
                
                if (existingPatient != null)
                {
                    ModelState.AddModelError("Email", "A patient with this email already exists.");
                    return View(patient);
                }

                patient.CreatedDate = DateTime.Now;
                patient.UpdatedDate = DateTime.Now;
                patient.RegistrationDate = DateTime.Now;
                patient.IsActive = true;
                
                _context.Add(patient);
                await _context.SaveChangesAsync();
                
                // Create user account for the patient
                var user = new User
                {
                    UserName = patient.Email,
                    Email = patient.Email,
                    FirstName = patient.FirstName,
                    LastName = patient.LastName,
                    Role = UserRole.Patient,
                    PatientId = patient.Id,
                    EmailConfirmed = true
                };
                
                var result = await _userManager.CreateAsync(user, password);
                
                if (result.Succeeded)
                {
                    // Add user to Patient role
                    var roleName = UserRole.Patient.ToString();
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                    await _userManager.AddToRoleAsync(user, roleName);
                    
                    TempData["SuccessMessage"] = "Patient registration successful. You can now log in with your credentials."; 
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    // If user creation failed, remove the patient record
                    _context.Patients.Remove(patient);
                    await _context.SaveChangesAsync();
                    return View(patient);
                }
            }
            return View(patient);
        }

        // POST: Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,Phone,DateOfBirth,Gender,Address,EmergencyContact,BloodType,Allergies,MedicalHistory")] Patient patient)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.Email == patient.Email);
                
                if (existingPatient != null)
                {
                    ModelState.AddModelError("Email", "A patient with this email already exists.");
                    return View(patient);
                }

                patient.CreatedDate = DateTime.Now;
                patient.UpdatedDate = DateTime.Now;
                
                _context.Add(patient);
                await _context.SaveChangesAsync();
                
                // Send real-time notification
                await _notificationService.NotifyPatientChangeAsync(patient.Id, "created");
                
                TempData["SuccessMessage"] = "Patient created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // GET: Patient/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,Phone,DateOfBirth,Gender,Address,EmergencyContact,BloodType,Allergies,MedicalHistory,CreatedDate")] Patient patient)
        {
            if (id != patient.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if email already exists for another patient
                    var existingPatient = await _context.Patients
                        .FirstOrDefaultAsync(p => p.Email == patient.Email && p.Id != patient.Id);
                    
                    if (existingPatient != null)
                    {
                        ModelState.AddModelError("Email", "A patient with this email already exists.");
                        return View(patient);
                    }

                    patient.UpdatedDate = DateTime.Now;
                    _context.Update(patient);
                    await _context.SaveChangesAsync();
                    
                    // Send real-time notification
                    await _notificationService.NotifyPatientChangeAsync(patient.Id, "updated");
                    
                    TempData["SuccessMessage"] = "Patient updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExists(patient.Id))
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
            return View(patient);
        }

        // GET: Patient/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.Appointments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // POST: Patient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Appointments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient != null)
            {
                // Check if patient has any appointments
                if (patient.Appointments.Any())
                {
                    TempData["ErrorMessage"] = "Cannot delete patient. Patient has existing appointments.";
                    return RedirectToAction(nameof(Delete), new { id = id });
                }

                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
                
                // Send real-time notification
                await _notificationService.NotifyPatientChangeAsync(patient.Id, "deleted");
                
                TempData["SuccessMessage"] = "Patient deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.Id == id);
        }

        // API: Get patients for calendar
        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _context.Patients
                .Where(p => p.IsActive)
                .Select(p => new {
                    id = p.Id,
                    firstName = p.FirstName,
                    lastName = p.LastName,
                    email = p.Email,
                    phone = p.Phone
                })
                .ToListAsync();

            return Json(patients);
        }

        // GET: Patient/Documents/5
        public async Task<IActionResult> Documents(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // GET: Patient/GetDocuments/5
        [HttpGet]
        public async Task<IActionResult> GetDocuments(int id)
        {
            var documents = await _context.PatientDocuments
                .Where(d => d.PatientId == id && d.IsActive)
                .OrderByDescending(d => d.UploadDate)
                .Select(d => new {
                    id = d.Id,
                    fileName = d.FileName,
                    originalFileName = d.OriginalFileName,
                    contentType = d.ContentType,
                    fileSize = d.FileSize,
                    documentType = d.DocumentType,
                    description = d.Description,
                    uploadDate = d.UploadDate
                })
                .ToListAsync();

            return Json(documents);
        }

        // POST: Patient/UploadDocument
        [HttpPost]
        public async Task<IActionResult> UploadDocument(int patientId, IFormFile file, string documentType, string? description)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a file to upload.";
                return RedirectToAction("Documents", new { id = patientId });
            }

            try
            {
                var documentService = HttpContext.RequestServices.GetRequiredService<IDocumentService>();
                
                if (!documentService.IsValidDocumentFile(file))
                {
                    TempData["ErrorMessage"] = "Invalid file type or file too large (max 10MB).";
                    return RedirectToAction("Documents", new { id = patientId });
                }

                await documentService.SaveDocumentAsync(file, patientId, documentType, description, User.Identity!.Name!);
                TempData["SuccessMessage"] = "Document uploaded successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error uploading document: " + ex.Message;
            }

            return RedirectToAction("Documents", new { id = patientId });
        }

        // POST: Patient/UploadPhoto
        [HttpPost]
        public async Task<IActionResult> UploadPhoto(int patientId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a photo to upload.";
                return RedirectToAction("Documents", new { id = patientId });
            }

            try
            {
                var documentService = HttpContext.RequestServices.GetRequiredService<IDocumentService>();
                
                if (!documentService.IsValidImageFile(file))
                {
                    TempData["ErrorMessage"] = "Invalid image file or file too large (max 10MB).";
                    return RedirectToAction("Documents", new { id = patientId });
                }

                var fileName = await documentService.SaveFileAsync(file, "Photo", patientId);
                
                var patient = await _context.Patients.FindAsync(patientId);
                if (patient != null)
                {
                    patient.PhotoPath = fileName;
                    patient.UpdatedDate = DateTime.Now;
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Photo uploaded successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error uploading photo: " + ex.Message;
            }

            return RedirectToAction("Documents", new { id = patientId });
        }

        // POST: Patient/DeleteDocument
        [HttpPost]
        public async Task<IActionResult> DeleteDocument(int documentId)
        {
            try
            {
                var documentService = HttpContext.RequestServices.GetRequiredService<IDocumentService>();
                var success = await documentService.DeleteDocumentAsync(documentId);
                
                return Json(new { success });
            }
            catch (Exception)
            {
                return Json(new { success = false });
            }
        }
    }
}