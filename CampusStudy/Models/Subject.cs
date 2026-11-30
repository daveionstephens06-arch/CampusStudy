using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.Models
{
    [Index(nameof(CourseCode), IsUnique = true)]
    public class Subject
    {
        public int SubjectId { get; set; }

        [Required]
        [StringLength(20)]
        public string CourseCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Department { get; set; } = string.Empty;

        public virtual ICollection<TutoringSession> TutoringSessions { get; set; } = new List<TutoringSession>();
    }
}
