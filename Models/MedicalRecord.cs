using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [Required]
        public int DoctorId { get; set; }
        
        public int? AppointmentId { get; set; }
        
        [Required]
        public DateTime VisitDate { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string ChiefComplaint { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? PresentIllnessHistory { get; set; }
        
        [StringLength(1000)]
        public string? PhysicalExamination { get; set; }
        
        [StringLength(500)]
        public string? VitalSigns { get; set; }
        
        [StringLength(1000)]
        public string? Diagnosis { get; set; }
        
        [StringLength(1000)]
        public string? Treatment { get; set; }
        
        [StringLength(1000)]
        public string? Prescription { get; set; }
        
        [StringLength(500)]
        public string? LabTests { get; set; }
        
        [StringLength(500)]
        public string? Imaging { get; set; }
        
        [StringLength(1000)]
        public string? FollowUpInstructions { get; set; }
        
        public DateTime? NextVisitDate { get; set; }
        
        [StringLength(2000)]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; } = null!;
        
        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; } = null!;
        
        [ForeignKey("AppointmentId")]
        public virtual Appointment? Appointment { get; set; }
        
        public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public virtual ICollection<LabResult> LabResults { get; set; } = new List<LabResult>();
    }
}