using Hospital.Shared.ViewModels.Insurance;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InsuranceTpaApiController : ControllerBase
{
    private readonly IInsuranceTpaService _insuranceService;

    public InsuranceTpaApiController(IInsuranceTpaService insuranceService)
    {
        _insuranceService = insuranceService;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var data = await _insuranceService.GetDashboardAsync();
        return Ok(data);
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost("panels")]
    public async Task<IActionResult> CreatePanel([FromBody] InsurancePanelVM model)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var ok = await _insuranceService.CreatePanelAsync(model, userId);
        return ok ? Ok(new { success = true }) : BadRequest(new { success = false });
    }

    [Authorize(Roles = "Admin,Receptionist,Nurse")]
    [HttpPost("policies")]
    public async Task<IActionResult> EnrollPolicy([FromBody] PatientPolicyVM model)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var ok = await _insuranceService.EnrollPolicyAsync(model, userId);
        return ok ? Ok(new { success = true }) : BadRequest(new { success = false });
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost("policies/{policyId}/verify")]
    public async Task<IActionResult> VerifyPolicy(int policyId, [FromQuery] string status)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var res = await _insuranceService.VerifyPolicyAsync(policyId, status, userId);
        return res.Success
            ? Ok(new { success = true, message = res.Message })
            : BadRequest(new { success = false, message = res.Message });
    }

    [Authorize(Roles = "Admin,Doctor,Receptionist,Nurse")]
    [HttpPost("claims/preauth")]
    public async Task<IActionResult> CreatePreAuth([FromBody] InsuranceClaimVM model)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var res = await _insuranceService.CreatePreAuthClaimAsync(model, userId);
        return res.Success
            ? Ok(new { success = true, message = res.Message })
            : BadRequest(new { success = false, message = res.Message });
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost("claims/{claimId}/decision")]
    public async Task<IActionResult> ProcessDecision(
        int claimId,
        [FromQuery] string decision,
        [FromQuery] decimal approvedAmount,
        [FromQuery] string? remarks)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 0;
        var res = await _insuranceService.ProcessClaimDecisionAsync(claimId, decision, approvedAmount, remarks, userId);
        return res.Success
            ? Ok(new { success = true, message = res.Message })
            : BadRequest(new { success = false, message = res.Message });
    }
}