namespace CampusStudy.Services
{
    public interface ISessionAnalyticsService
    {
        Task<double> GetAverageSessionDurationAsync();
        Task<int> GetTotalConfirmedBookingsAsync();
    }
}
