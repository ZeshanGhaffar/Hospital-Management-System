using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin,Receptionist,ITSupport")]
public class NotificationController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public NotificationController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    // 1. Notification Audit Logs
    public async Task<IActionResult> Logs()
    {
        var client = _httpClientFactory.CreateClient("API");
        var logs = await client.GetFromJsonAsync<List<NotificationLog>>("Notification/logs") ?? new();
        return View(logs);
    }

    // 2. Notification Templates Manager
    public async Task<IActionResult> Templates()
    {
        var client = _httpClientFactory.CreateClient("API");
        var templates = await client.GetFromJsonAsync<List<NotificationTemplate>>("Notification/templates") ?? new();
        return View(templates);
    }

    // 3. Send Manual Notification (GET)
    [HttpGet]
    public IActionResult Send() => View(new SendNotificationDto());

    // 4. Send Manual Notification (POST)
    [HttpPost]
    public async Task<IActionResult> Send(SendNotificationDto dto)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Notification/send", dto);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Logs));

        ModelState.AddModelError("", "Failed to send notification.");
        return View(dto);
    }
}