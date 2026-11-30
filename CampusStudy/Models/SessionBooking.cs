using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.Models
{
    [Index(nameof(TutoringSessionId), nameof(StudentUserId), IsUnique = true)]
    public class SessionBooking
    {
        public int SessionBookingId { get; set; }

        public int TutoringSessionId { get; set; }
        public virtual TutoringSession? TutoringSession { get; set; }

        [Required]
        public string StudentUserId { get; set; } = string.Empty;
        public virtual IdentityUser? StudentUser { get; set; }

        [Required]
        [EmailAddress]
        public string StudentEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Confirmed";

        public DateTime BookedAt { get; set; } = DateTime.UtcNow;
    }
}
