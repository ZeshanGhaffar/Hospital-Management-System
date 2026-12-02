using Hospital.Shared.ViewModels.Analytics;

namespace JwtAuth.Services.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsDashboardVM> GetDashboardAnalyticsAsync(DateTime? startDate, DateTime? endDate);
}