using Hospital.Shared.ViewModels.BloodBank;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BloodBankApiController : ControllerBase
{
    private readonly IBloodBankService _bloodBankService;

    public BloodBankApiController(IBloodBankService bloodBankService)
    {
        _bloodBankService = bloodBankService;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var data = await _bloodBankService.GetDashboardDataAsync();
        return Ok(data);
    }

    [Authorize(Roles = "Admin,Nurse,Receptionist")]
    [HttpPost("register-donor")]
    public async Task<IActionResult> RegisterDonor([FromBody] BloodDonorVM model)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var ok = await _bloodBankService.RegisterDonorAsync(model, userId);
        return ok ? Ok(new { success = true }) : BadRequest(new { success = false });
    }

    [Authorize(Roles = "Admin,Nurse")]
    [HttpPost("add-bag")]
    public async Task<IActionResult> AddBag([FromBody] BloodBagVM model)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var ok = await _bloodBankService.AddBloodBagAsync(model, userId);
        return ok ? Ok(new { success = true }) : BadRequest(new { success = false });
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpPost("issue-request")]
    public async Task<IActionResult> CreateIssueRequest([FromBody] BloodIssueRequestVM model)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var ok = await _bloodBankService.CreateIssueRequestAsync(model, userId);
        return ok ? Ok(new { success = true }) : BadRequest(new { success = false });
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpPost("cross-match-issue")]
    public async Task<IActionResult> CrossMatchIssue([FromQuery] int requestId, [FromQuery] int bagId)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var result = await _bloodBankService.CrossMatchAndIssueBagAsync(requestId, bagId, userId);
        return result.Success
            ? Ok(new { success = true, message = result.Message })
            : BadRequest(new { success = false, message = result.Message });
    }
}