using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notificationService;
    public NotificationController(INotificationService notificationService) => _notificationService = notificationService;

    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs() => Ok(await _notificationService.GetAllLogsAsync());

    [HttpGet("templates")]
    public async Task<IActionResult> GetTemplates() => Ok(await _notificationService.GetAllTemplatesAsync());

    [HttpPost("send")]
    public async Task<IActionResult> SendNotification([FromBody] SendNotificationDto dto)
    {
        bool success = false;
        if (dto.NotificationType.Equals("SMS", StringComparison.OrdinalIgnoreCase))
        {
            success = await _notificationService.SendSmsAsync(dto.RecipientContact, dto.CustomMessage, dto.RecipientName, dto.EventTrigger);
        }
        else
        {
            success = await _notificationService.SendEmailAsync(dto.RecipientContact, dto.Subject ?? "HIMS Notification", dto.CustomMessage, dto.RecipientName, dto.EventTrigger);
        }

        if (!success) return BadRequest("Failed to dispatch notification.");
        return Ok(new { message = "Notification dispatched and logged successfully." });
    }

    [HttpPost("template/save")]
    public async Task<IActionResult> SaveTemplate([FromBody] NotificationTemplate template)
    {
        var result = await _notificationService.SaveTemplateAsync(template);
        if (!result) return BadRequest("Failed to save template.");
        return Ok(new { message = "Notification template saved successfully." });
    }
}
