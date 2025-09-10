using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;
namespace HospitalManagement.Controllers
{
    [AllowAnonymous]
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Doctor
        public async Task<IActionResult> Index(string searchString, int? departmentFilter)
        {
            var doctors = _context.Doctors.Include(d => d.Department).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                doctors = doctors.Where(d => d.FirstName.Contains(searchString) ||
                                           d.LastName.Contains(searchString) ||
                                           d.Specialization.Contains(searchString));
            }

            if (departmentFilter.HasValue)
            {
                doctors = doctors.Where(d => d.DepartmentId == departmentFilter);
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["DepartmentFilter"] = departmentFilter;
            ViewBag.DepartmentList = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", departmentFilter);

            return View(await doctors.ToListAsync());
        }

        // GET: Doctor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.Department)
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // GET: Doctor/Create
        public async Task<IActionResult> Create()
        {
            ViewData["DepartmentId"] = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: Doctor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,Phone,Specialization,LicenseNumber,DateOfBirth,Gender,Address,DepartmentId")] Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                // Check if email or license number already exists
                if (await _context.Doctors.AnyAsync(d => d.Email == doctor.Email))
                {
                    ModelState.AddModelError("Email", "A doctor with this email already exists.");
                }
                else if (await _context.Doctors.AnyAsync(d => d.LicenseNumber == doctor.LicenseNumber))
                {
                    ModelState.AddModelError("LicenseNumber", "A doctor with this license number already exists.");
                }
                else
                {
                    doctor.HireDate = DateTime.Now;
                    _context.Add(doctor);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Doctor created successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            
            ViewData["DepartmentId"] = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", doctor.DepartmentId);
            return View(doctor);
        }

        // GET: Doctor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            
            ViewData["DepartmentId"] = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", doctor.DepartmentId);
            return View(doctor);
        }

        // POST: Doctor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,Phone,Specialization,LicenseNumber,DateOfBirth,Gender,Address,HireDate,IsActive,DepartmentId")] Doctor doctor)
        {
            if (id != doctor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if email or license number already exists for other doctors
                    if (await _context.Doctors.AnyAsync(d => d.Email == doctor.Email && d.Id != doctor.Id))
                    {
                        ModelState.AddModelError("Email", "A doctor with this email already exists.");
                    }
                    else if (await _context.Doctors.AnyAsync(d => d.LicenseNumber == doctor.LicenseNumber && d.Id != doctor.Id))
                    {
                        ModelState.AddModelError("LicenseNumber", "A doctor with this license number already exists.");
                    }
                    else
                    {
                        _context.Update(doctor);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Doctor updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorExists(doctor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            
            ViewData["DepartmentId"] = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", doctor.DepartmentId);
            return View(doctor);
        }

        // GET: Doctor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.Department)
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // POST: Doctor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == id);
                
            if (doctor != null)
            {
                // Check if doctor has appointments
                if (doctor.Appointments.Any())
                {
                    TempData["ErrorMessage"] = "Cannot delete doctor with existing appointments.";
                    return RedirectToAction(nameof(Index));
                }
                
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Doctor deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DoctorExists(int id)
        {
            return _context.Doctors.Any(e => e.Id == id);
        }

        // API: Get doctors for calendar
        [HttpGet]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await _context.Doctors
                .Where(d => d.IsActive)
                .Select(d => new {
                    id = d.Id,
                    firstName = d.FirstName,
                    lastName = d.LastName,
                    specialization = d.Specialization,
                    email = d.Email,
                    phone = d.Phone
                })
                .ToListAsync();

            return Json(doctors);
        }
    }
}