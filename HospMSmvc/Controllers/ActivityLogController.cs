using Hospital.Shared.ViewModels;
using Hospital.Shared.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;



[Authorize(Roles = "Admin")]
public class ActivityLogController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ActivityLogController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("ActivityLog/get");
        var logs = await response.Content.ReadFromJsonAsync<List<ActivityLogVM>>() ?? new();
        return View(logs);
    }
}