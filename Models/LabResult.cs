using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class LabResult
    {
        public int Id { get; set; }
        
        [Required]
        public int MedicalRecordId { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [Required]
        public int DoctorId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string TestName { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? TestCode { get; set; }
        
        [StringLength(200)]
        public string? TestCategory { get; set; }
        
        [StringLength(500)]
        public string? Result { get; set; }
        
        [StringLength(100)]
        public string? Unit { get; set; }
        
        [StringLength(200)]
        public string? ReferenceRange { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Cancelled
        
        [StringLength(100)]
        public string? AbnormalFlag { get; set; } // Normal, High, Low, Critical
        
        public DateTime OrderDate { get; set; }
        public DateTime? CollectionDate { get; set; }
        public DateTime? ResultDate { get; set; }
        
        [StringLength(200)]
        public string? Laboratory { get; set; }
        
        [StringLength(100)]
        public string? Technician { get; set; }
        
        [StringLength(1000)]
        public string? Comments { get; set; }
        
        [StringLength(1000)]
        public string? Notes { get; set; }
        
        public bool IsActive { get; set; } = true;
        public bool IsCritical { get; set; } = false;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        
        // Navigation properties
        [ForeignKey("MedicalRecordId")]
        public virtual MedicalRecord MedicalRecord { get; set; } = null!;
        
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; } = null!;
        
        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; } = null!;
        
        [NotMapped]
        public bool IsCompleted => Status == "Completed";
        
        [NotMapped]
        public bool IsPending => Status == "Pending";
        
        [NotMapped]
        public string DisplayResult => !string.IsNullOrEmpty(Result) ? $"{Result} {Unit}" : "Pending";
    }
}