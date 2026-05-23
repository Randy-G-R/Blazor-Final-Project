using EventEase.Models;

namespace EventEase.Services
{
    public class AttendanceService
    {
        private readonly List<AttendanceRecord> attendanceRecords = new();

        public void RegisterAttendance(RegistrationModel registration)
        {
            attendanceRecords.Add(new AttendanceRecord
            {
                UserName = registration.Name,
                Email = registration.Email,
                EventId = registration.EventId,
                RegisteredAt = DateTime.Now
            });
        }

        public List<AttendanceRecord> GetAttendance()
        {
            return attendanceRecords;
        }

        public int GetAttendanceCount(int eventId)
        {
            return attendanceRecords.Count(a => a.EventId == eventId);
        }
    }
}