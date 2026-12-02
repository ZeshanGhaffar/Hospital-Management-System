using Hospital.Shared.ViewModels.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin")]
public class AnalyticsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AnalyticsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
    {
        var client = _httpClientFactory.CreateClient("API");

        string query = $"?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";
        var response = await client.GetAsync($"Analytics/dashboard{query}");

        var model = new AnalyticsDashboardVM();
        if (response.IsSuccessStatusCode)
        {
            model = await response.Content.ReadFromJsonAsync<AnalyticsDashboardVM>() ?? new AnalyticsDashboardVM();
        }

        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd") ?? DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd");

        return View(model);
    }
}
