using HospitalManagement.Models;

namespace HospitalManagement.Services
{
    public interface IDocumentService
    {
        Task<string> SaveFileAsync(IFormFile file, string documentType, int patientId);
        Task<PatientDocument> SaveDocumentAsync(IFormFile file, int patientId, string documentType, string? description, string uploadedBy);
        Task<bool> DeleteDocumentAsync(int documentId);
        Task<List<PatientDocument>> GetPatientDocumentsAsync(int patientId);
        Task<PatientDocument?> GetDocumentAsync(int documentId);
        string GetDocumentPath(string fileName);
        bool IsValidImageFile(IFormFile file);
        bool IsValidDocumentFile(IFormFile file);
    }
}