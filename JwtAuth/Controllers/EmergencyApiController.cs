using Hospital.Shared.ViewModels.Emergency;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmergencyApiController : ControllerBase
{
    private readonly IEmergencyService _emergencyService;

    public EmergencyApiController(IEmergencyService emergencyService)
    {
        _emergencyService = emergencyService;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet("cases")]
    public async Task<IActionResult> GetAllCases()
    {
        var list = await _emergencyService.GetAllActiveErCasesAsync();
        return Ok(list);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpGet("case/{id}")]
    public async Task<IActionResult> GetCaseById(int id)
    {
        var res = await _emergencyService.GetErCaseByIdAsync(id);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpPost("triage-intake")]
    public async Task<IActionResult> TriageIntake([FromBody] EmergencyTriageVM model)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var success = await _emergencyService.CreateErCaseAsync(model, userId);
        if (!success) return BadRequest(new { success = false, message = "Failed to record ER Triage." });

        return Ok(new { success = true, message = "Patient successfully triaged into ER Queue." });
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpPost("update-outcome")]
    public async Task<IActionResult> UpdateOutcome([FromQuery] int id, [FromQuery] string status, [FromQuery] string outcome)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var success = await _emergencyService.UpdateErStatusAndOutcomeAsync(id, status, outcome, userId);
        if (!success) return BadRequest(new { success = false, message = "Failed to update ER case." });

        return Ok(new { success = true, message = "ER case outcome updated successfully." });
    }
}