using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class User : IdentityUser
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public int? DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public int? StaffId { get; set; }
        public Staff? Staff { get; set; }

        public int? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }

    public enum UserRole
    {
        Admin = 1,
        Doctor = 2,
        Receptionist = 3,
        Nurse = 4,
        Patient = 5,
        Visitor = 6
    }
}