using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class Prescription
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
        public string MedicationName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Dosage { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string Frequency { get; set; } = string.Empty;
        
        [Required]
        public int Duration { get; set; } // Duration in days
        
        [StringLength(50)]
        public string DurationUnit { get; set; } = "days";
        
        [StringLength(500)]
        public string? Instructions { get; set; }
        
        [StringLength(200)]
        public string? Route { get; set; } // Oral, IV, IM, etc.
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public bool IsActive { get; set; } = true;
        public bool IsCompleted { get; set; } = false;
        
        [StringLength(1000)]
        public string? Notes { get; set; }
        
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
        public string DisplayDuration => $"{Duration} {DurationUnit}";
        
        [NotMapped]
        public bool IsExpired => DateTime.Now > EndDate;
    }
}