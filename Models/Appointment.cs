using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public enum AppointmentStatus
    {
        Scheduled,
        Confirmed,
        InProgress,
        Completed,
        Cancelled,
        NoShow
    }
    
    public enum AppointmentType
    {
        Consultation,
        FollowUp,
        Emergency,
        Routine
    }
    
    public class Appointment
    {
        public int Id { get; set; }
        
        [Required]
        public DateTime AppointmentDate { get; set; }
        
        [Required]
        public TimeSpan AppointmentTime { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Reason { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? Notes { get; set; }
        
        [StringLength(1000)]
        public string? Diagnosis { get; set; }
        
        [StringLength(1000)]
        public string? Treatment { get; set; }
        
        [StringLength(500)]
        public string? Prescription { get; set; }
        
        public int Duration { get; set; } = 30; // Duration in minutes
        
        public AppointmentType AppointmentType { get; set; } = AppointmentType.Consultation;
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal ConsultationFee { get; set; }
        
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedDate { get; set; }
        
        // Foreign keys
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        
        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; } = null!;
        
        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; } = null!;
        
        [NotMapped]
        public DateTime FullAppointmentDateTime => AppointmentDate.Date + AppointmentTime;
    }
}