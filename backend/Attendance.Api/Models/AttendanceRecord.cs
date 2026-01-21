namespace Attendance.Api.Models
{
    public class AttendanceRecord
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsPresent { get; set; }
        public DateTime Date { get; set; }
    }
}
