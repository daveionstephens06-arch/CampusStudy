using System.ComponentModel.DataAnnotations;
using CampusStudy.Validation;

namespace CampusStudy.Models
{
    public class SessionInput
    {
        [Required(ErrorMessage = "Give the tutoring session a topic")]
        [StringLength(120, ErrorMessage = "Keep the topic under 120 characters")]
        public string Topic { get; set; } = string.Empty;

        [Required]
        [FutureDate]
        public DateTime StartTime { get; set; }

        [Range(15, 240, ErrorMessage = "Duration must be between 15 and 240 minutes")]
        public int DurationMins { get; set; } = 60;

        [StringLength(300)]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "SubjectId is required")]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "StudyRoomId is required")]
        public int StudyRoomId { get; set; }
    }
}
