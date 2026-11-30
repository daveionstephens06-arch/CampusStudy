using System.ComponentModel.DataAnnotations;
using CampusStudy.Validation;

namespace CampusStudy.Models
{
    public class TutoringSession
    {
        public int TutoringSessionId { get; set; }

        [Required]
        [StringLength(120)]
        public string Topic { get; set; } = string.Empty;

        [Required]
        [FutureDate]
        public DateTime StartTime { get; set; }

        [Range(15, 240, ErrorMessage = "Duration must be between 15 and 240 minutes.")]
        public int DurationMins { get; set; } = 60;

        [StringLength(300)]
        public string? Notes { get; set; }

        [Required]
        public int SubjectId { get; set; }
        public virtual Subject? Subject { get; set; }

        [Required]
        public int StudyRoomId { get; set; }
        public virtual StudyRoom? StudyRoom { get; set; }

        public virtual ICollection<SessionBooking> SessionBookings { get; set; } = new List<SessionBooking>();
    }
}
