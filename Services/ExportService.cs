using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using iTextSharp.text;
using iTextSharp.text.pdf;
using HospitalManagement.Models;

namespace HospitalManagement.Services
{
    public class ExportService
    {
        public byte[] ExportToPdf(string title, List<object> data, Dictionary<string, string> headers)
        {
            using (var memoryStream = new MemoryStream())
            {
                var document = new Document(PageSize.A4, 25, 25, 30, 30);
                var writer = PdfWriter.GetInstance(document, memoryStream);
                
                document.Open();
                
                // Add title
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
                var titleParagraph = new Paragraph(title, titleFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20
                };
                document.Add(titleParagraph);
                
                // Add generation date
                var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.GRAY);
                var dateParagraph = new Paragraph($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}", dateFont)
                {
                    Alignment = Element.ALIGN_RIGHT,
                    SpacingAfter = 20
                };
                document.Add(dateParagraph);
                
                // Create table
                var table = new PdfPTable(headers.Count)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 10
                };
                
                // Add headers
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.WHITE);
                foreach (var header in headers.Values)
                {
                    var cell = new PdfPCell(new Phrase(header, headerFont))
                    {
                        BackgroundColor = new BaseColor(52, 58, 64),
                        Padding = 8,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    table.AddCell(cell);
                }
                
                // Add data rows
                var dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
                foreach (var item in data)
                {
                    var itemType = item.GetType();
                    foreach (var headerKey in headers.Keys)
                    {
                        var property = itemType.GetProperty(headerKey);
                        var value = property?.GetValue(item)?.ToString() ?? "";
                        
                        var cell = new PdfPCell(new Phrase(value, dataFont))
                        {
                            Padding = 6,
                            HorizontalAlignment = Element.ALIGN_LEFT
                        };
                        table.AddCell(cell);
                    }
                }
                
                document.Add(table);
                document.Close();
                
                return memoryStream.ToArray();
            }
        }
        
        public byte[] ExportToExcel(string title, List<object> data, Dictionary<string, string> headers)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(title);
                
                // Add title
                worksheet.Cells[1, 1].Value = title;
                worksheet.Cells[1, 1, 1, headers.Count].Merge = true;
                worksheet.Cells[1, 1].Style.Font.Size = 16;
                worksheet.Cells[1, 1].Style.Font.Bold = true;
                worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                
                // Add generation date
                worksheet.Cells[2, 1].Value = $"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                worksheet.Cells[2, 1, 2, headers.Count].Merge = true;
                worksheet.Cells[2, 1].Style.Font.Size = 10;
                worksheet.Cells[2, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                
                // Add headers
                var headerRow = 4;
                var col = 1;
                foreach (var header in headers.Values)
                {
                    worksheet.Cells[headerRow, col].Value = header;
                    worksheet.Cells[headerRow, col].Style.Font.Bold = true;
                    worksheet.Cells[headerRow, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[headerRow, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(52, 58, 64));
                    worksheet.Cells[headerRow, col].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    col++;
                }
                
                // Add data
                var row = headerRow + 1;
                foreach (var item in data)
                {
                    col = 1;
                    var itemType = item.GetType();
                    foreach (var headerKey in headers.Keys)
                    {
                        var property = itemType.GetProperty(headerKey);
                        var value = property?.GetValue(item);
                        worksheet.Cells[row, col].Value = value;
                        col++;
                    }
                    row++;
                }
                
                // Auto-fit columns
                worksheet.Cells.AutoFitColumns();
                
                // Add borders
                var dataRange = worksheet.Cells[headerRow, 1, row - 1, headers.Count];
                dataRange.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                
                return package.GetAsByteArray();
            }
        }
        
        public byte[] ExportToCsv(List<object> data, Dictionary<string, string> headers)
        {
            var csv = new StringBuilder();
            
            // Add headers
            csv.AppendLine(string.Join(",", headers.Values.Select(h => $"\"{h}\"")));
            
            // Add data
            foreach (var item in data)
            {
                var values = new List<string>();
                var itemType = item.GetType();
                
                foreach (var headerKey in headers.Keys)
                {
                    var property = itemType.GetProperty(headerKey);
                    var value = property?.GetValue(item)?.ToString() ?? "";
                    values.Add($"\"{value.Replace("\"", "\"\"")}\"");
                }
                
                csv.AppendLine(string.Join(",", values));
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }
        
        // Specific export methods for different data types
        public byte[] ExportAppointmentsToPdf(List<Appointment> appointments)
        {
            var headers = new Dictionary<string, string>
            {
                { "Id", "ID" },
                { "PatientName", "Patient" },
                { "DoctorName", "Doctor" },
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
                AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
                AppointmentTime = a.AppointmentTime.ToString(@"hh\:mm"),
                Status = a.Status.ToString(),
                AppointmentType = a.AppointmentType.ToString()
            }).Cast<object>().ToList();
            
            return ExportToPdf("Appointments Report", data, headers);
        }
        
        public byte[] ExportPatientsToExcel(List<Patient> patients)
        {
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
            
            return ExportToExcel("Patients Report", data, headers);
        }
        
        public byte[] ExportDoctorsToCsv(List<Doctor> doctors)
        {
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
            
            return ExportToCsv(data, headers);
        }
    }
}