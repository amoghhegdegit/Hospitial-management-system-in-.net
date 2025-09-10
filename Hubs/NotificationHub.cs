using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace HospitalManagement.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = Context.User?.FindFirst(ClaimTypes.Role)?.Value;
            
            if (!string.IsNullOrEmpty(userId))
            {
                // Add user to their personal group
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
                
                // Add user to role-based groups
                if (!string.IsNullOrEmpty(userRole))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"role_{userRole}");
                }
            }
            
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = Context.User?.FindFirst(ClaimTypes.Role)?.Value;
            
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
                
                if (!string.IsNullOrEmpty(userRole))
                {
                    await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"role_{userRole}");
                }
            }
            
            await base.OnDisconnectedAsync(exception);
        }

        // Method to send notification to specific user
        public async Task SendNotificationToUser(string userId, object notification)
        {
            await Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", notification);
        }

        // Method to send notification to all users with specific role
        public async Task SendNotificationToRole(string role, object notification)
        {
            await Clients.Group($"role_{role}").SendAsync("ReceiveNotification", notification);
        }

        // Method to broadcast notification to all connected users
        public async Task BroadcastNotification(object notification)
        {
            await Clients.All.SendAsync("ReceiveNotification", notification);
        }

        // Method to update dashboard statistics in real-time
        public async Task UpdateDashboardStats(object stats)
        {
            await Clients.All.SendAsync("UpdateDashboardStats", stats);
        }

        // Method to notify about appointment changes
        public async Task NotifyAppointmentChange(string type, object appointmentData)
        {
            await Clients.All.SendAsync("AppointmentChanged", type, appointmentData);
        }

        // Method to notify about patient updates
        public async Task NotifyPatientUpdate(string type, object patientData)
        {
            await Clients.Group("role_Doctor").SendAsync("PatientUpdated", type, patientData);
            await Clients.Group("role_Admin").SendAsync("PatientUpdated", type, patientData);
        }
    }
}