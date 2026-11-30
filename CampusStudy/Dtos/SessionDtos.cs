namespace CampusStudy.Models
{
    public class SessionDto
    {
        public int Id { get; set; }
        public string Topic { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public int DurationMins { get; set; }
        public string? Notes { get; set; }

        public int SubjectId { get; set; }
        public string? CourseCode { get; set; }

        public int StudyRoomId { get; set; }
        public string? RoomCode { get; set; }
        public int MaxCapacity { get; set; }
        public int ConfirmedBookings { get; set; }
    }
}
