using CampusStudy.Data;
using CampusStudy.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class SubjectsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<SubjectsController> _logger;

        public SubjectsController(AppDbContext db, ILogger<SubjectsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult New() => View(new Subject());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Subject subject)
        {
            if (!ModelState.IsValid) return View("New", subject);

            try
            {
                _db.Subjects.Add(subject);
                await _db.SaveChangesAsync();
                TempData["Message"] = $"Subject '{subject.CourseCode}' added!";
                return RedirectToAction("Index", "Sessions");
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Duplicate CourseCode {CourseCode}", subject.CourseCode);
                if (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
                    ModelState.AddModelError("CourseCode", "A subject with this Course Code already exists.");
                return View("New", subject);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var subject = _db.Subjects.Find(id);
            return subject == null ? NotFound() : View(subject);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, Subject subject)
        {
            if (id != subject.SubjectId) return NotFound();
            if (!ModelState.IsValid) return View("Edit", subject);

            _db.Update(subject);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Subject '{subject.CourseCode}' updated!";
            return RedirectToAction("Index", "Sessions");
        }
    }
}
