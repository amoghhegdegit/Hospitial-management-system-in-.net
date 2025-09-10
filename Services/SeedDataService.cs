using Microsoft.AspNetCore.Identity;
using HospitalManagement.Models;
using HospitalManagement.Data;

namespace HospitalManagement.Services
{
    public class SeedDataService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public SeedDataService(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Ensure roles exist
            await EnsureRolesAsync();
            
            // Create demo users
            await CreateDemoUsersAsync();
        }

        private async Task EnsureRolesAsync()
        {
            string[] roles = { "Admin", "Doctor", "Receptionist", "Nurse", "Patient", "Visitor" };
            
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private async Task CreateDemoUsersAsync()
        {
            // Demo Admin User
            await CreateUserIfNotExistsAsync(
                "admin@hospital.com",
                "Admin123",
                "Admin",
                "User",
                UserRole.Admin
            );

            // Demo Doctor User
            await CreateUserIfNotExistsAsync(
                "doctor@hospital.com",
                "Doctor123",
                "Dr. John",
                "Smith",
                UserRole.Doctor
            );

            // Demo Receptionist User
            await CreateUserIfNotExistsAsync(
                "receptionist@hospital.com",
                "Reception123",
                "Jane",
                "Doe",
                UserRole.Receptionist
            );

            // Demo Nurse User
            await CreateUserIfNotExistsAsync(
                "nurse@hospital.com",
                "Nurse123",
                "Mary",
                "Johnson",
                UserRole.Nurse
            );
        }

        private async Task CreateUserIfNotExistsAsync(
            string email,
            string password,
            string firstName,
            string lastName,
            UserRole role)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
                return;

            var user = new User
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Role = role,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, role.ToString());
            }
        }
    }
}