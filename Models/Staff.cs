using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public enum StaffRole
    {
        Nurse,
        Technician,
        Administrator,
        Receptionist,
        Pharmacist,
        Security,
        Maintenance,
        Other
    }
    
    public class Staff
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;
        
        public DateTime? DateOfBirth { get; set; }
        
        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string EmployeeId { get; set; } = string.Empty;
        
        public StaffRole Role { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }
        
        public DateTime HireDate { get; set; } = DateTime.Now;
        
        public DateTime? TerminationDate { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedDate { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        [StringLength(50)]
        public string? Shift { get; set; }
        
        [StringLength(100)]
        public string? EmergencyContact { get; set; }
        
        [Phone]
        public string? EmergencyPhone { get; set; }
        
        [StringLength(500)]
        public string? Qualifications { get; set; }
        
        [StringLength(1000)]
        public string? Notes { get; set; }
        
        // Foreign key
        public int DepartmentId { get; set; }
        
        // Navigation properties
        [ForeignKey("DepartmentId")]
        public virtual Department Department { get; set; } = null!;
        
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}