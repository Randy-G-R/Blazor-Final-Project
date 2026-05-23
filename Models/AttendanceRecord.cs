namespace EventEase.Models
{
    public class AttendanceRecord
    {
        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int EventId { get; set; }

        public DateTime RegisteredAt { get; set; }
    }
}