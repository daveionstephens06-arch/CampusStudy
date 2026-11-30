using System.Security.Claims;
using CampusStudy.Data;
using CampusStudy.Models;
using CampusStudy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.Controllers
{
    public class SessionsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ISessionAnalyticsService _analytics;
        private readonly ILogger<SessionsController> _logger;

        public SessionsController(AppDbContext db, ISessionAnalyticsService analytics, ILogger<SessionsController> logger)
        {
            _db = db;
            _analytics = analytics;
            _logger = logger;
        }

        // VISITOR + AUTHENTICATED: List, Search, Filter & Sort (Eager Loading via Include)
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(int? subject_id, string? search_text, string? sort_by)
        {
            ViewData["PageHeader"] = "Upcoming Tutoring Sessions";
            ViewBag.Subjects = new SelectList(_db.Subjects, "SubjectId", "CourseCode", subject_id);
            ViewBag.AvgDuration = await _analytics.GetAverageSessionDurationAsync();

            IQueryable<TutoringSession> query = _db.TutoringSessions
                .Include(s => s.Subject)
                .Include(s => s.StudyRoom);

            if (subject_id.HasValue)
                query = query.Where(s => s.SubjectId == subject_id.Value);

            if (!string.IsNullOrWhiteSpace(search_text))
                query = query.Where(s => s.Topic.Contains(search_text) || s.Subject!.CourseCode.Contains(search_text));

            query = sort_by == "subject"
                ? query.OrderBy(s => s.Subject!.CourseCode)
                : query.OrderBy(s => s.StartTime);

            return View(await query.ToListAsync());
        }

        // VISITOR + AUTHENTICATED: Details (Demonstrates Lazy Loading on SessionBookings)
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Details(int id)
        {
            var session = _db.TutoringSessions.Find(id);
            if (session == null) return NotFound();
            return View(session);
        }

        // RAW SQL vs LINQ Comparison (Section A)
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> RawSqlCompare()
        {
            int minDuration = 60;
            ViewBag.RawSqlSessions = await _db.TutoringSessions
                .FromSql($"SELECT * FROM TutoringSessions WHERE DurationMins >= {minDuration}")
                .ToListAsync();

            ViewBag.LinqSessions = await _db.TutoringSessions
                .Where(s => s.DurationMins >= minDuration)
                .ToListAsync();

            return View();
        }

        // STUDENT: Book a Seat (Enforces room capacity & prevents duplicate bookings)
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookSeat(int sessionId)
        {
            var session = await _db.TutoringSessions
                .Include(s => s.StudyRoom)
                .Include(s => s.SessionBookings)
                .FirstOrDefaultAsync(s => s.TutoringSessionId == sessionId);

            if (session == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var userEmail = User.Identity?.Name ?? "student@campusstudy.local";

            int activeCount = session.SessionBookings.Count(b => b.Status == "Confirmed");
            if (session.StudyRoom != null && activeCount >= session.StudyRoom.MaxCapacity)
            {
                TempData["Error"] = "This study room has reached maximum capacity.";
                return RedirectToAction(nameof(Details), new { id = sessionId });
            }

            try
            {
                _db.SessionBookings.Add(new SessionBooking
                {
                    TutoringSessionId = sessionId,
                    StudentUserId = userId,
                    StudentEmail = userEmail,
                    Status = "Confirmed",
                    BookedAt = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
                TempData["Message"] = $"Seat reserved for '{session.Topic}'!";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Duplicate or failed booking by user {UserId} for session {SessionId}", userId, sessionId);
                TempData["Error"] = "You already have a booking for this session.";
            }

            return RedirectToAction(nameof(MyBookings));
        }

        // STUDENT: 'My Bookings' Dashboard (User-scoped records only)
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookings = await _db.SessionBookings
                .Include(b => b.TutoringSession)
                    .ThenInclude(s => s!.Subject)
                .Include(b => b.TutoringSession)
                    .ThenInclude(s => s!.StudyRoom)
                .Where(b => b.StudentUserId == userId)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();

            return View(bookings);
        }

        // STUDENT: Cancel Own Booking
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var booking = await _db.SessionBookings
                .FirstOrDefaultAsync(b => b.SessionBookingId == bookingId && b.StudentUserId == userId);

            if (booking == null) return NotFound();

            _db.SessionBookings.Remove(booking);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Your study session booking was cancelled.";
            return RedirectToAction(nameof(MyBookings));
        }

        // ADMIN: Create, Edit, Delete TutoringSessions
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult New()
        {
            PopulateDropdowns();
            return View(new TutoringSession { StartTime = DateTime.Now.AddDays(1) });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TutoringSession new_session)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns(new_session.SubjectId, new_session.StudyRoomId);
                return View("New", new_session);
            }

            _db.TutoringSessions.Add(new_session);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Session '{new_session.Topic}' scheduled!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var session = _db.TutoringSessions.Find(id);
            if (session == null) return NotFound();

            PopulateDropdowns(session.SubjectId, session.StudyRoomId);
            return View(session);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, TutoringSession edited_session)
        {
            if (id != edited_session.TutoringSessionId) return NotFound();

            if (!ModelState.IsValid)
            {
                PopulateDropdowns(edited_session.SubjectId, edited_session.StudyRoomId);
                return View("Edit", edited_session);
            }

            _db.Update(edited_session);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Session '{edited_session.Topic}' updated!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var session = _db.TutoringSessions
                .Include(s => s.Subject)
                .Include(s => s.StudyRoom)
                .FirstOrDefault(s => s.TutoringSessionId == id);
            if (session == null) return NotFound();
            return View(session);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await _db.TutoringSessions.FindAsync(id);
            if (session == null) return NotFound();

            _db.TutoringSessions.Remove(session);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Session '{session.Topic}' deleted.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns(int? subjectId = null, int? roomId = null)
        {
            ViewBag.Subjects = new SelectList(_db.Subjects, "SubjectId", "CourseCode", subjectId);
            ViewBag.StudyRooms = new SelectList(_db.StudyRooms, "StudyRoomId", "RoomCode", roomId);
        }
    }
}
