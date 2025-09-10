using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Services
{
    public interface IAppointmentService
    {
        Task<List<TimeSlot>> GetAvailableTimeSlotsAsync(int doctorId, DateTime date);
        Task<bool> IsTimeSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time, int duration = 30);
        Task<bool> HasConflictingAppointmentAsync(int doctorId, DateTime appointmentDateTime, int duration, int? excludeAppointmentId = null);
        Task<List<Appointment>> GetDoctorAppointmentsForDateAsync(int doctorId, DateTime date);
    }

    public class TimeSlot
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; }
        public string DisplayTime => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    }

    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly TimeSpan _workingHoursStart = new TimeSpan(9, 0, 0); // 9:00 AM
        private readonly TimeSpan _workingHoursEnd = new TimeSpan(17, 0, 0);   // 5:00 PM
        private readonly TimeSpan _lunchBreakStart = new TimeSpan(12, 0, 0);   // 12:00 PM
        private readonly TimeSpan _lunchBreakEnd = new TimeSpan(13, 0, 0);     // 1:00 PM
        private readonly int _defaultSlotDuration = 30; // 30 minutes

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TimeSlot>> GetAvailableTimeSlotsAsync(int doctorId, DateTime date)
        {
            var timeSlots = new List<TimeSlot>();
            var existingAppointments = await GetDoctorAppointmentsForDateAsync(doctorId, date);

            // Generate time slots from working hours
            var currentTime = _workingHoursStart;
            while (currentTime < _workingHoursEnd)
            {
                var endTime = currentTime.Add(TimeSpan.FromMinutes(_defaultSlotDuration));
                
                // Skip lunch break
                if (currentTime >= _lunchBreakStart && currentTime < _lunchBreakEnd)
                {
                    currentTime = _lunchBreakEnd;
                    continue;
                }

                // Check if this time slot conflicts with existing appointments
                var isAvailable = !existingAppointments.Any(a => 
                    a.AppointmentTime <= currentTime && 
                    a.AppointmentTime.Add(TimeSpan.FromMinutes(a.Duration)) > currentTime);

                // Don't allow appointments in the past
                if (date.Date == DateTime.Today && currentTime <= DateTime.Now.TimeOfDay)
                {
                    isAvailable = false;
                }

                timeSlots.Add(new TimeSlot
                {
                    StartTime = currentTime,
                    EndTime = endTime,
                    IsAvailable = isAvailable
                });

                currentTime = currentTime.Add(TimeSpan.FromMinutes(_defaultSlotDuration));
            }

            return timeSlots;
        }

        public async Task<bool> IsTimeSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time, int duration = 30)
        {
            // Check if time is within working hours
            if (time < _workingHoursStart || time >= _workingHoursEnd)
                return false;

            // Check if time conflicts with lunch break
            var endTime = time.Add(TimeSpan.FromMinutes(duration));
            if ((time >= _lunchBreakStart && time < _lunchBreakEnd) ||
                (endTime > _lunchBreakStart && endTime <= _lunchBreakEnd) ||
                (time < _lunchBreakStart && endTime > _lunchBreakEnd))
                return false;

            // Check if time is in the past
            if (date.Date == DateTime.Today && time <= DateTime.Now.TimeOfDay)
                return false;

            // Check for conflicting appointments
            return !await HasConflictingAppointmentAsync(doctorId, date.Date + time, duration);
        }

        public async Task<bool> HasConflictingAppointmentAsync(int doctorId, DateTime appointmentDateTime, int duration, int? excludeAppointmentId = null)
        {
            var appointmentEnd = appointmentDateTime.AddMinutes(duration);
            var appointmentDate = appointmentDateTime.Date;
            var appointmentTime = appointmentDateTime.TimeOfDay;

            var conflictingAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId && 
                           a.AppointmentDate.Date == appointmentDate &&
                           a.Status != AppointmentStatus.Cancelled &&
                           a.Status != AppointmentStatus.NoShow &&
                           (excludeAppointmentId == null || a.Id != excludeAppointmentId))
                .Select(a => new { a.AppointmentTime, a.Duration })
                .ToListAsync();

            return conflictingAppointments.Any(existing =>
            {
                var existingStart = existing.AppointmentTime;
                var existingEnd = existingStart.Add(TimeSpan.FromMinutes(existing.Duration));
                
                // Check for overlap
                return appointmentTime < existingEnd && appointmentTime.Add(TimeSpan.FromMinutes(duration)) > existingStart;
            });
        }

        public async Task<List<Appointment>> GetDoctorAppointmentsForDateAsync(int doctorId, DateTime date)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId && 
                           a.AppointmentDate.Date == date.Date &&
                           a.Status != AppointmentStatus.Cancelled &&
                           a.Status != AppointmentStatus.NoShow)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();
        }
    }
}