using CampusStudy.Data;
using CampusStudy.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.Controllers.Api
{
    [ApiController]
    [Route("api/sessions")]
    public class SessionsApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SessionsApiController(AppDbContext db)
        {
            _db = db;
        }

        private static SessionDto ToDto(TutoringSession session)
        {
            SessionDto dto = new SessionDto();
            dto.Id = session.TutoringSessionId;
            dto.Topic = session.Topic;
            dto.StartTime = session.StartTime;
            dto.DurationMins = session.DurationMins;
            dto.Notes = session.Notes;
            dto.SubjectId = session.SubjectId;
            dto.StudyRoomId = session.StudyRoomId;

            if (session.Subject != null)
            {
                dto.CourseCode = session.Subject.CourseCode;
            }

            if (session.StudyRoom != null)
            {
                dto.RoomCode = session.StudyRoom.RoomCode;
                dto.MaxCapacity = session.StudyRoom.MaxCapacity;
            }

            if (session.SessionBookings != null)
            {
                dto.ConfirmedBookings = session.SessionBookings.Count(b => b.Status == "Confirmed");
            }

            return dto;
        }

        private bool ForeignKeysAreValid(int subjectId, int studyRoomId)
        {
            bool valid = true;

            if (_db.Subjects.Find(subjectId) == null)
            {
                ModelState.AddModelError("SubjectId", "There is no subject with that Id.");
                valid = false;
            }

            if (_db.StudyRooms.Find(studyRoomId) == null)
            {
                ModelState.AddModelError("StudyRoomId", "There is no study room with that Id.");
                valid = false;
            }

            return valid;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult GetAll()
        {
            List<TutoringSession> sessions = _db.TutoringSessions
                .Include(s => s.Subject)
                .Include(s => s.StudyRoom)
                .Include(s => s.SessionBookings)
                .OrderBy(s => s.StartTime)
                .ToList();

            List<SessionDto> result = new List<SessionDto>();
            foreach (TutoringSession session in sessions)
            {
                result.Add(ToDto(session));
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public IActionResult GetOne(int id)
        {
            TutoringSession? session = _db.TutoringSessions
                .Include(s => s.Subject)
                .Include(s => s.StudyRoom)
                .Include(s => s.SessionBookings)
                .FirstOrDefault(s => s.TutoringSessionId == id);

            if (session == null)
            {
                return NotFound();
            }

            return Ok(ToDto(session));
        }

        [Authorize(Policy = "ApiAdmin")]
        [HttpPost]
        public IActionResult Create(SessionInput input)
        {
            if (!ForeignKeysAreValid(input.SubjectId, input.StudyRoomId))
            {
                return ValidationProblem(ModelState);
            }

            bool roomConflict = _db.TutoringSessions
                .Any(s => s.StudyRoomId == input.StudyRoomId && s.StartTime == input.StartTime);
            if (roomConflict)
            {
                return Conflict(new { message = "That study room is already scheduled at this start time." });
            }

            TutoringSession session = new TutoringSession();
            session.Topic = input.Topic;
            session.StartTime = input.StartTime;
            session.DurationMins = input.DurationMins;
            session.Notes = input.Notes;
            session.SubjectId = input.SubjectId;
            session.StudyRoomId = input.StudyRoomId;

            _db.TutoringSessions.Add(session);
            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "That tutoring session conflicts with an existing schedule." });
            }

            _db.Entry(session).Reference(s => s.Subject).Load();
            _db.Entry(session).Reference(s => s.StudyRoom).Load();

            return CreatedAtAction(nameof(GetOne), new { id = session.TutoringSessionId }, ToDto(session));
        }

        [Authorize(Policy = "ApiAdmin")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, SessionInput input)
        {
            TutoringSession? session = _db.TutoringSessions.Find(id);
            if (session == null)
            {
                return NotFound();
            }

            if (!ForeignKeysAreValid(input.SubjectId, input.StudyRoomId))
            {
                return ValidationProblem(ModelState);
            }

            bool roomConflict = _db.TutoringSessions
                .Any(s => s.TutoringSessionId != id && s.StudyRoomId == input.StudyRoomId && s.StartTime == input.StartTime);
            if (roomConflict)
            {
                return Conflict(new { message = "Another session already uses that study room at this time." });
            }

            session.Topic = input.Topic;
            session.StartTime = input.StartTime;
            session.DurationMins = input.DurationMins;
            session.Notes = input.Notes;
            session.SubjectId = input.SubjectId;
            session.StudyRoomId = input.StudyRoomId;

            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Unable to update tutoring session due to a database conflict." });
            }

            return NoContent();
        }

        [Authorize(Policy = "ApiAdmin")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            TutoringSession? session = _db.TutoringSessions.Find(id);
            if (session == null)
            {
                return NotFound();
            }

            _db.TutoringSessions.Remove(session);
            _db.SaveChanges();
            return NoContent();
        }
    }
}
