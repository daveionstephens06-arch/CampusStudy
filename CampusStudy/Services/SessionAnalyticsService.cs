using CampusStudy.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusStudy.Services
{
    public class SessionAnalyticsService : ISessionAnalyticsService
    {
        private readonly AppDbContext _db;

        public SessionAnalyticsService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<double> GetAverageSessionDurationAsync()
        {
            if (!await _db.TutoringSessions.AnyAsync()) return 0;
            return Math.Round(await _db.TutoringSessions.AverageAsync(s => s.DurationMins), 1);
        }

        public async Task<int> GetTotalConfirmedBookingsAsync()
        {
            return await _db.SessionBookings.CountAsync(b => b.Status == "Confirmed");
        }
    }
}
