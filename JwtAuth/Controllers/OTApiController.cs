using Hospital.Shared.ViewModels.Op_Th___Surgical_Management;
using Hospital.Shared.ViewModels.Op_Th___Surgical_Management;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OTApiController : ControllerBase
{
    private readonly IOTService _otService;

    public OTApiController(IOTService otService)
    {
        _otService = otService;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpGet("surgeries")]
    public async Task<IActionResult> GetAllSurgeries()
    {
        var list = await _otService.GetAllSurgeriesAsync();
        return Ok(list);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpGet("surgery/{id}")]
    public async Task<IActionResult> GetSurgeryById(int id)
    {
        var res = await _otService.GetSurgeryByIdAsync(id);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [Authorize(Roles = "Admin,Doctor")]
    [HttpPost("book-surgery")]
    public async Task<IActionResult> BookSurgery([FromBody] SurgeryBookingVM model)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var success = await _otService.CreateSurgeryBookingAsync(model, userId);
        if (!success) return BadRequest(new { success = false, message = "Failed to book surgery." });

        return Ok(new { success = true, message = "Surgery booked successfully." });
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpPost("update-status")]
    public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] string status)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var success = await _otService.UpdateSurgeryStatusAsync(id, status, userId);
        if (!success) return BadRequest(new { success = false, message = "Failed to update status." });

        return Ok(new { success = true, message = "Status updated successfully." });
    }

    [Authorize(Roles = "Admin,Doctor")]
    [HttpPost("save-theatre-log")]
    public async Task<IActionResult> SaveTheatreLog([FromBody] TheatreLogUpdateVM model)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var success = await _otService.SaveTheatreLogAsync(model, userId);
        if (!success) return BadRequest(new { success = false, message = "Failed to save theatre log." });

        return Ok(new { success = true, message = "Theatre log & post-op notes saved successfully." });
    }
}