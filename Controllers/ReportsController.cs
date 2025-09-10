using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Services;
using HospitalManagement.Models;
using System.Globalization;

namespace HospitalManagement.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ExportService _exportService;

        public ReportsController(ApplicationDbContext context, ExportService exportService)
        {
            _context = context;
            _exportService = exportService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ExportAppointments(string format, DateTime? startDate, DateTime? endDate, int? departmentId)
        {
            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
                .AsQueryable();

            // Apply filters
            if (startDate.HasValue)
                query = query.Where(a => a.AppointmentDate >= startDate.Value);
            
            if (endDate.HasValue)
                query = query.Where(a => a.AppointmentDate <= endDate.Value);
            
            if (departmentId.HasValue)
                query = query.Where(a => a.Doctor.DepartmentId == departmentId.Value);

            var appointments = await query.OrderBy(a => a.AppointmentDate).ToListAsync();

            byte[] fileBytes;
            string fileName;
            string contentType;

            switch (format.ToLower())
            {
                case "pdf":
                    fileBytes = _exportService.ExportAppointmentsToPdf(appointments);
                    fileName = $"Appointments_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    contentType = "application/pdf";
                    break;
                case "excel":
                    var headers = new Dictionary<string, string>
                    {
                        { "Id", "ID" },
                        { "PatientName", "Patient" },
                        { "DoctorName", "Doctor" },
                        { "DepartmentName", "Department" },
                        { "AppointmentDate", "Date" },
                        { "AppointmentTime", "Time" },
                        { "Status", "Status" },
                        { "AppointmentType", "Type" }
                    };
                    
                    var data = appointments.Select(a => new
                    {
                        Id = a.Id,
                        PatientName = a.Patient != null ? (a.Patient.FirstName + " " + a.Patient.LastName) : "N/A",
                        DoctorName = a.Doctor != null ? (a.Doctor.FirstName + " " + a.Doctor.LastName) : "N/A",
                        DepartmentName = a.Doctor?.Department?.Name ?? "N/A",
                        AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
                        AppointmentTime = a.AppointmentTime.ToString(@"hh\:mm"),
                        Status = a.Status.ToString(),
                        AppointmentType = a.AppointmentType.ToString()
                    }).Cast<object>().ToList();
                    
                    fileBytes = _exportService.ExportToExcel("Appointments Report", data, headers);
                    fileName = $"Appointments_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case "csv":
                    var csvHeaders = new Dictionary<string, string>
                    {
                        { "Id", "ID" },
                        { "PatientName", "Patient" },
                        { "DoctorName", "Doctor" },
                        { "DepartmentName", "Department" },
                        { "AppointmentDate", "Date" },
                        { "AppointmentTime", "Time" },
                        { "Status", "Status" },
                        { "AppointmentType", "Type" }
                    };
                    
                    var csvData = appointments.Select(a => new
                    {
                        Id = a.Id,
                        PatientName = a.Patient != null ? (a.Patient.FirstName + " " + a.Patient.LastName) : "N/A",
                        DoctorName = a.Doctor != null ? (a.Doctor.FirstName + " " + a.Doctor.LastName) : "N/A",
                        DepartmentName = a.Doctor?.Department?.Name ?? "N/A",
                        AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
                        AppointmentTime = a.AppointmentTime.ToString(@"hh\:mm"),
                        Status = a.Status.ToString(),
                        AppointmentType = a.AppointmentType.ToString()
                    }).Cast<object>().ToList();
                    
                    fileBytes = _exportService.ExportToCsv(csvData, csvHeaders);
                    fileName = $"Appointments_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                    contentType = "text/csv";
                    break;
                default:
                    return BadRequest("Invalid format specified");
            }

            return File(fileBytes, contentType, fileName);
        }

        [HttpPost]
        public async Task<IActionResult> ExportPatients(string format, string searchTerm, int? departmentId)
        {
            var query = _context.Patients.AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => (p.FirstName + " " + p.LastName).Contains(searchTerm) || 
                                        p.Email.Contains(searchTerm) || 
                                        p.Phone.Contains(searchTerm));
            }

            var patients = await query.OrderBy(p => p.FirstName).ThenBy(p => p.LastName).ToListAsync();

            byte[] fileBytes;
            string fileName;
            string contentType;

            switch (format.ToLower())
            {
                case "pdf":
                    var headers = new Dictionary<string, string>
                    {
                        { "Id", "ID" },
                        { "Name", "Name" },
                        { "Email", "Email" },
                        { "Phone", "Phone" },
                        { "DateOfBirth", "Date of Birth" },
                        { "Gender", "Gender" },
                        { "Address", "Address" }
                    };
                    
                    var data = patients.Select(p => new
                    {
                        Id = p.Id,
                        Name = p.FirstName + " " + p.LastName,
                        Email = p.Email,
                        Phone = p.Phone,
                        DateOfBirth = p.DateOfBirth.ToString("yyyy-MM-dd"),
                        Gender = p.Gender.ToString(),
                        Address = p.Address
                    }).Cast<object>().ToList();
                    
                    fileBytes = _exportService.ExportToPdf("Patients Report", data, headers);
                    fileName = $"Patients_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    contentType = "application/pdf";
                    break;
                case "excel":
                    fileBytes = _exportService.ExportPatientsToExcel(patients);
                    fileName = $"Patients_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case "csv":
                    var csvHeaders = new Dictionary<string, string>
                    {
                        { "Id", "ID" },
                        { "Name", "Name" },
                        { "Email", "Email" },
                        { "Phone", "Phone" },
                        { "DateOfBirth", "Date of Birth" },
                        { "Gender", "Gender" },
                        { "Address", "Address" }
                    };
                    
                    var csvData = patients.Select(p => new
                    {
                        Id = p.Id,
                        Name = p.FirstName + " " + p.LastName,
                        Email = p.Email,
                        Phone = p.Phone,
                        DateOfBirth = p.DateOfBirth.ToString("yyyy-MM-dd"),
                        Gender = p.Gender.ToString(),
                        Address = p.Address
                    }).Cast<object>().ToList();
                    
                    fileBytes = _exportService.ExportToCsv(csvData, csvHeaders);
                    fileName = $"Patients_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                    contentType = "text/csv";
                    break;
                default:
                    return BadRequest("Invalid format specified");
            }

            return File(fileBytes, contentType, fileName);
        }

        [HttpPost]
        public async Task<IActionResult> ExportDoctors(string format, int? departmentId)
        {
            var query = _context.Doctors
                .Include(d => d.Department)
                .AsQueryable();

            // Apply filters
            if (departmentId.HasValue)
                query = query.Where(d => d.DepartmentId == departmentId.Value);

            var doctors = await query.OrderBy(d => d.FirstName).ThenBy(d => d.LastName).ToListAsync();

            byte[] fileBytes;
            string fileName;
            string contentType;

            switch (format.ToLower())
            {
                case "pdf":
                    var headers = new Dictionary<string, string>
                    {
                        { "Id", "ID" },
                        { "Name", "Name" },
                        { "Email", "Email" },
                        { "Phone", "Phone" },
                        { "Specialization", "Specialization" },
                        { "DepartmentName", "Department" },
                        { "LicenseNumber", "License Number" }
                    };
                    
                    var data = doctors.Select(d => new
                    {
                        Id = d.Id,
                        Name = d.FirstName + " " + d.LastName,
                        Email = d.Email,
                        Phone = d.Phone,
                        Specialization = d.Specialization,
                        DepartmentName = d.Department?.Name ?? "N/A",
                        LicenseNumber = d.LicenseNumber
                    }).Cast<object>().ToList();
                    
                    fileBytes = _exportService.ExportToPdf("Doctors Report", data, headers);
                    fileName = $"Doctors_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    contentType = "application/pdf";
                    break;
                case "excel":
                    var excelHeaders = new Dictionary<string, string>
                    {
                        { "Id", "ID" },
                        { "Name", "Name" },
                        { "Email", "Email" },
                        { "Phone", "Phone" },
                        { "Specialization", "Specialization" },
                        { "DepartmentName", "Department" },
                        { "LicenseNumber", "License Number" }
                    };
                    
                    var excelData = doctors.Select(d => new
                    {
                        Id = d.Id,
                        Name = d.FirstName + " " + d.LastName,
                        Email = d.Email,
                        Phone = d.Phone,
                        Specialization = d.Specialization,
                        DepartmentName = d.Department?.Name ?? "N/A",
                        LicenseNumber = d.LicenseNumber
                    }).Cast<object>().ToList();
                    
                    fileBytes = _exportService.ExportToExcel("Doctors Report", excelData, excelHeaders);
                    fileName = $"Doctors_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case "csv":
                    fileBytes = _exportService.ExportDoctorsToCsv(doctors);
                    fileName = $"Doctors_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                    contentType = "text/csv";
                    break;
                default:
                    return BadRequest("Invalid format specified");
            }

            return File(fileBytes, contentType, fileName);
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments
                .Select(d => new { id = d.Id, name = d.Name })
                .ToListAsync();
            
            return Json(departments);
        }

        [HttpGet]
        public async Task<IActionResult> GetReportData(string reportType, DateTime? startDate, DateTime? endDate)
        {
            object result;

            switch (reportType?.ToLower())
            {
                case "appointments":
                    var appointmentsQuery = _context.Appointments.AsQueryable();
                    
                    if (startDate.HasValue)
                        appointmentsQuery = appointmentsQuery.Where(a => a.AppointmentDate >= startDate.Value);
                    
                    if (endDate.HasValue)
                        appointmentsQuery = appointmentsQuery.Where(a => a.AppointmentDate <= endDate.Value);
                    
                    var appointmentStats = await appointmentsQuery
                        .GroupBy(a => a.AppointmentDate.Date)
                        .Select(g => new { date = g.Key.ToString("yyyy-MM-dd"), count = g.Count() })
                        .OrderBy(x => x.date)
                        .ToListAsync();
                    
                    result = new { data = appointmentStats, total = appointmentStats.Sum(x => x.count) };
                    break;
                    
                case "patients":
                    var patientsQuery = _context.Patients.AsQueryable();
                    
                    if (startDate.HasValue)
                        patientsQuery = patientsQuery.Where(p => p.DateOfBirth >= startDate.Value);
                    
                    var patientStats = await patientsQuery
                        .GroupBy(p => p.Gender)
                        .Select(g => new { gender = g.Key.ToString(), count = g.Count() })
                        .ToListAsync();
                    
                    result = new { data = patientStats, total = patientStats.Sum(x => x.count) };
                    break;
                    
                default:
                    return BadRequest("Invalid report type");
            }

            return Json(result);
        }
    }
}