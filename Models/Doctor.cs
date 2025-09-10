using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class Doctor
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
        
        [Required]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;
        
        public DateTime DateOfBirth { get; set; }
        
        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? Address { get; set; }
        
        public DateTime HireDate { get; set; } = DateTime.Now;
        
        [StringLength(100)]
        public string? AvailableDays { get; set; }
        
        public TimeSpan? AvailableTimeStart { get; set; }
        
        public TimeSpan? AvailableTimeEnd { get; set; }
        
        public TimeSpan? AvailableTo { get; set; }
 
        public TimeSpan? AvailableFrom { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal ConsultationFee { get; set; }
        
        [StringLength(500)]
        public string? Qualifications { get; set; }
        
        public int Experience { get; set; } = 0; // Years of experience
        
        public int YearsOfExperience { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        
        // Foreign key
        public int DepartmentId { get; set; }
        
        // Navigation properties
        [ForeignKey("DepartmentId")]
        public virtual Department Department { get; set; } = null!;
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}