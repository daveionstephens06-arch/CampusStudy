using CampusStudy.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.ViewComponents
{
    public class CampusStatsViewComponent : ViewComponent
    {
        private readonly AppDbContext _db;
        public CampusStatsViewComponent(AppDbContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.SessionCount = await _db.TutoringSessions.CountAsync();
            ViewBag.BookingCount = await _db.SessionBookings.CountAsync();
            return View();
        }
    }
}
