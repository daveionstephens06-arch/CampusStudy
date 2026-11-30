using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.Models
{
    [Index(nameof(RoomCode), IsUnique = true)]
    public class StudyRoom
    {
        public int StudyRoomId { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomCode { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Building { get; set; } = string.Empty;

        [Range(1, 50, ErrorMessage = "Room capacity must be between 1 and 50.")]
        public int MaxCapacity { get; set; }

        public virtual ICollection<TutoringSession> TutoringSessions { get; set; } = new List<TutoringSession>();
    }
}
