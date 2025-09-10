using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
        private readonly string[] _allowedDocumentExtensions = { ".pdf", ".doc", ".docx", ".txt", ".rtf" };
        private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

        public DocumentService(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string documentType, int patientId)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "patients", patientId.ToString());
            
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }

        public async Task<PatientDocument> SaveDocumentAsync(IFormFile file, int patientId, string documentType, string? description, string uploadedBy)
        {
            var fileName = await SaveFileAsync(file, documentType, patientId);

            var document = new PatientDocument
            {
                PatientId = patientId,
                FileName = fileName,
                OriginalFileName = file.FileName,
                ContentType = file.ContentType,
                FileSize = file.Length,
                DocumentType = documentType,
                Description = description,
                UploadedBy = uploadedBy,
                UploadDate = DateTime.Now
            };

            _context.PatientDocuments.Add(document);
            await _context.SaveChangesAsync();

            return document;
        }

        public async Task<bool> DeleteDocumentAsync(int documentId)
        {
            var document = await _context.PatientDocuments.FindAsync(documentId);
            if (document == null) return false;

            // Delete physical file
            var filePath = Path.Combine(_environment.WebRootPath, "uploads", "patients", document.PatientId.ToString(), document.FileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Delete database record
            _context.PatientDocuments.Remove(document);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<PatientDocument>> GetPatientDocumentsAsync(int patientId)
        {
            return await _context.PatientDocuments
                .Where(d => d.PatientId == patientId && d.IsActive)
                .OrderByDescending(d => d.UploadDate)
                .ToListAsync();
        }

        public async Task<PatientDocument?> GetDocumentAsync(int documentId)
        {
            return await _context.PatientDocuments
                .Include(d => d.Patient)
                .FirstOrDefaultAsync(d => d.Id == documentId);
        }

        public string GetDocumentPath(string fileName)
        {
            return $"/uploads/patients/{fileName}";
        }

        public bool IsValidImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;
            if (file.Length > MaxFileSize) return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedImageExtensions.Contains(extension);
        }

        public bool IsValidDocumentFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;
            if (file.Length > MaxFileSize) return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedDocumentExtensions.Contains(extension) || _allowedImageExtensions.Contains(extension);
        }
    }
}