using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Hubs;
using HospitalManagement.Models;
using System.Security.Claims;

namespace HospitalManagement.Services
{
    public interface INotificationService
    {
        Task SendNotificationToUserAsync(string userId, string title, string message, string type = "info", string priority = "medium");
        Task SendNotificationToRoleAsync(string role, string title, string message, string type = "info", string priority = "medium");
        Task BroadcastNotificationAsync(string title, string message, string type = "info", string priority = "medium");
        Task NotifyAppointmentChangeAsync(string changeType, Appointment appointment);
        Task NotifyPatientUpdateAsync(string updateType, Patient patient);
        Task UpdateDashboardStatsAsync();
        Task NotifyLabResultAsync(LabResult labResult);
        Task NotifyEmergencyAsync(string message, string location);
    }

    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IServiceProvider _serviceProvider;

        public NotificationService(IHubContext<NotificationHub> hubContext, IServiceProvider serviceProvider)
        {
            _hubContext = hubContext;
            _serviceProvider = serviceProvider;
        }

        public async Task SendNotificationToUserAsync(string userId, string title, string message, string type = "info", string priority = "medium")
        {
            var notification = CreateNotification(title, message, type, priority);
            await _hubContext.Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", notification);
        }

        public async Task SendNotificationToRoleAsync(string role, string title, string message, string type = "info", string priority = "medium")
        {
            var notification = CreateNotification(title, message, type, priority);
            await _hubContext.Clients.Group($"role_{role}").SendAsync("ReceiveNotification", notification);
        }

        public async Task BroadcastNotificationAsync(string title, string message, string type = "info", string priority = "medium")
        {
            var notification = CreateNotification(title, message, type, priority);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);
        }

        public async Task NotifyAppointmentChangeAsync(string changeType, Appointment appointment)
        {
            var notification = new
            {
                id = Guid.NewGuid().ToString(),
                type = "appointment",
                title = $"Appointment {changeType}",
                message = $"Appointment with Dr. {appointment.Doctor?.FirstName} {appointment.Doctor?.LastName} has been {changeType.ToLower()}",
                time = DateTime.Now,
                read = false,
                priority = "high",
                data = new
                {
                    appointmentId = appointment.Id,
                    patientName = $"{appointment.Patient?.FirstName} {appointment.Patient?.LastName}",
                    doctorName = $"{appointment.Doctor?.FirstName} {appointment.Doctor?.LastName}",
                    appointmentDate = appointment.AppointmentDate,
                    changeType = changeType
                }
            };

            // Notify the patient
            if (appointment.Patient?.UserId != null)
            {
                await _hubContext.Clients.Group($"user_{appointment.Patient.UserId}").SendAsync("ReceiveNotification", notification);
            }

            // Notify the doctor
            if (appointment.Doctor?.UserId != null)
            {
                await _hubContext.Clients.Group($"user_{appointment.Doctor.UserId}").SendAsync("ReceiveNotification", notification);
            }

            // Notify all admins and staff
            await _hubContext.Clients.Group("role_Admin").SendAsync("ReceiveNotification", notification);
            await _hubContext.Clients.Group("role_Staff").SendAsync("ReceiveNotification", notification);

            // Send appointment change event
            await _hubContext.Clients.All.SendAsync("AppointmentChanged", changeType, appointment);
        }

        public async Task NotifyPatientUpdateAsync(string updateType, Patient patient)
        {
            var notification = CreateNotification(
                $"Patient {updateType}",
                $"Patient {patient.FirstName} {patient.LastName} has been {updateType.ToLower()}",
                "patient",
                "medium"
            );

            // Notify doctors and admins
            await _hubContext.Clients.Group("role_Doctor").SendAsync("ReceiveNotification", notification);
            await _hubContext.Clients.Group("role_Admin").SendAsync("ReceiveNotification", notification);

            // Send patient update event
            await _hubContext.Clients.Group("role_Doctor").SendAsync("PatientUpdated", updateType, patient);
            await _hubContext.Clients.Group("role_Admin").SendAsync("PatientUpdated", updateType, patient);
        }

        public async Task UpdateDashboardStatsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var stats = new
            {
                totalPatients = await context.Patients.CountAsync(),
                todayAppointments = await context.Appointments
                    .Where(a => a.AppointmentDate.Date == DateTime.Today)
                    .CountAsync(),
                activeDoctors = await context.Doctors
                    .Where(d => d.IsActive)
                    .CountAsync(),
                emergencyCases = await context.Appointments
                    .Where(a => a.AppointmentDate.Date == DateTime.Today && a.IsEmergency)
                    .CountAsync(),
                lastUpdated = DateTime.Now
            };

            await _hubContext.Clients.All.SendAsync("UpdateDashboardStats", stats);
        }

        public async Task NotifyLabResultAsync(LabResult labResult)
        {
            var notification = CreateNotification(
                "Lab Results Available",
                $"Lab results for {labResult.TestName} are now available",
                "lab",
                labResult.IsCritical ? "high" : "medium"
            );

            // Notify the patient
            if (labResult.Patient?.UserId != null)
            {
                await _hubContext.Clients.Group($"user_{labResult.Patient.UserId}").SendAsync("ReceiveNotification", notification);
            }

            // Notify the doctor
            if (labResult.Doctor?.UserId != null)
            {
                await _hubContext.Clients.Group($"user_{labResult.Doctor.UserId}").SendAsync("ReceiveNotification", notification);
            }

            // If critical, notify all medical staff
            if (labResult.IsCritical)
            {
                await _hubContext.Clients.Group("role_Doctor").SendAsync("ReceiveNotification", notification);
                await _hubContext.Clients.Group("role_Admin").SendAsync("ReceiveNotification", notification);
            }
        }

        public async Task NotifyEmergencyAsync(string message, string location)
        {
            var notification = CreateNotification(
                "Emergency Alert",
                $"{message} - Location: {location}",
                "emergency",
                "high"
            );

            // Notify all medical staff immediately
            await _hubContext.Clients.Group("role_Doctor").SendAsync("ReceiveNotification", notification);
            await _hubContext.Clients.Group("role_Admin").SendAsync("ReceiveNotification", notification);
            await _hubContext.Clients.Group("role_Staff").SendAsync("ReceiveNotification", notification);

            // Send emergency alert event
            await _hubContext.Clients.All.SendAsync("EmergencyAlert", new { message, location, timestamp = DateTime.Now });
        }

        private object CreateNotification(string title, string message, string type, string priority)
        {
            return new
            {
                id = Guid.NewGuid().ToString(),
                type = type,
                title = title,
                message = message,
                time = DateTime.Now,
                read = false,
                priority = priority
            };
        }
    }
}