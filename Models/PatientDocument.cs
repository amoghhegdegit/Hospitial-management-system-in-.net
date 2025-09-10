using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    public class PatientDocument
    {
        public int Id { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        public string OriginalFileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string ContentType { get; set; } = string.Empty;
        
        [Required]
        public long FileSize { get; set; }
        
        [Required]
        [StringLength(50)]
        public string DocumentType { get; set; } = string.Empty; // Photo, MedicalRecord, Insurance, etc.
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [Required]
        public DateTime UploadDate { get; set; } = DateTime.Now;
        
        [StringLength(100)]
        public string? UploadedBy { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; } = null!;
    }
    
    public enum DocumentType
    {
        Photo,
        MedicalRecord,
        Insurance,
        LabReport,
        Prescription,
        Other
    }
}