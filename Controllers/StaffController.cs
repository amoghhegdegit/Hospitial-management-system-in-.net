using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Authorization;

namespace HospitalManagement.Controllers
{
    [AllowAnonymous]
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Staff
        public async Task<IActionResult> Index(string searchString, string departmentFilter, string roleFilter)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["DepartmentFilter"] = departmentFilter;
            ViewData["RoleFilter"] = roleFilter;
            ViewData["DepartmentList"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name");

            var staff = _context.Staff
                .Include(s => s.Department)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                staff = staff.Where(s => s.LastName.Contains(searchString)
                                      || s.FirstName.Contains(searchString)
                                      || s.Email.Contains(searchString)
                                      || s.EmployeeId.Contains(searchString)
                                      || s.Position.Contains(searchString));
            }

            if (!String.IsNullOrEmpty(departmentFilter) && int.TryParse(departmentFilter, out int deptId))
            {
                staff = staff.Where(s => s.DepartmentId == deptId);
            }

            if (!String.IsNullOrEmpty(roleFilter))
            {
                if (Enum.TryParse<StaffRole>(roleFilter, out var role))
                {
                    staff = staff.Where(s => s.Role == role);
                }
            }

            staff = staff.OrderBy(s => s.LastName).ThenBy(s => s.FirstName);

            return View(await staff.ToListAsync());
        }

        // GET: Staff/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var staff = await _context.Staff
                .Include(s => s.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (staff == null)
            {
                return NotFound();
            }

            return View(staff);
        }

        // GET: Staff/Create
        public IActionResult Create()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name");
            return View();
        }

        // POST: Staff/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,Phone,DateOfBirth,Gender,Address,EmployeeId,Role,Position,Salary,HireDate,DepartmentId,Shift")] Staff staff)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingStaffByEmail = await _context.Staff
                    .FirstOrDefaultAsync(s => s.Email == staff.Email);
                
                if (existingStaffByEmail != null)
                {
                    ModelState.AddModelError("Email", "A staff member with this email already exists.");
                    ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", staff.DepartmentId);
                    return View(staff);
                }

                // Check if employee ID already exists
                var existingStaffByEmployeeId = await _context.Staff
                    .FirstOrDefaultAsync(s => s.EmployeeId == staff.EmployeeId);
                
                if (existingStaffByEmployeeId != null)
                {
                    ModelState.AddModelError("EmployeeId", "A staff member with this employee ID already exists.");
                    ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", staff.DepartmentId);
                    return View(staff);
                }

                staff.IsActive = true;
                staff.CreatedDate = DateTime.Now;
                staff.UpdatedDate = DateTime.Now;
                
                _context.Add(staff);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Staff member created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", staff.DepartmentId);
            return View(staff);
        }

        // GET: Staff/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var staff = await _context.Staff.FindAsync(id);
            if (staff == null)
            {
                return NotFound();
            }

            ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", staff.DepartmentId);
            return View(staff);
        }

        // POST: Staff/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,Phone,DateOfBirth,Gender,Address,EmployeeId,Role,Position,Salary,HireDate,TerminationDate,IsActive,DepartmentId,Shift,CreatedDate")] Staff staff)
        {
            if (id != staff.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if email already exists for another staff member
                    var existingStaffByEmail = await _context.Staff
                        .FirstOrDefaultAsync(s => s.Email == staff.Email && s.Id != staff.Id);
                    
                    if (existingStaffByEmail != null)
                    {
                        ModelState.AddModelError("Email", "A staff member with this email already exists.");
                        ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", staff.DepartmentId);
                        return View(staff);
                    }

                    // Check if employee ID already exists for another staff member
                    var existingStaffByEmployeeId = await _context.Staff
                        .FirstOrDefaultAsync(s => s.EmployeeId == staff.EmployeeId && s.Id != staff.Id);
                    
                    if (existingStaffByEmployeeId != null)
                    {
                        ModelState.AddModelError("EmployeeId", "A staff member with this employee ID already exists.");
                        ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", staff.DepartmentId);
                        return View(staff);
                    }

                    staff.UpdatedDate = DateTime.Now;
                    _context.Update(staff);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Staff member updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StaffExists(staff.Id))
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

            ViewData["DepartmentId"] = new SelectList(_context.Departments.OrderBy(d => d.Name), "Id", "Name", staff.DepartmentId);
            return View(staff);
        }

        // GET: Staff/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var staff = await _context.Staff
                .Include(s => s.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (staff == null)
            {
                return NotFound();
            }

            return View(staff);
        }

        // POST: Staff/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff != null)
            {
                _context.Staff.Remove(staff);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Staff member deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Staff/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff != null)
            {
                staff.IsActive = false;
                staff.TerminationDate = DateTime.Now;
                staff.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Staff member deactivated successfully.";
            }

            return RedirectToAction(nameof(Details), new { id = id });
        }

        // POST: Staff/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff != null)
            {
                staff.IsActive = true;
                staff.TerminationDate = null;
                staff.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Staff member activated successfully.";
            }

            return RedirectToAction(nameof(Details), new { id = id });
        }

        private bool StaffExists(int id)
        {
            return _context.Staff.Any(e => e.Id == id);
        }
    }
}