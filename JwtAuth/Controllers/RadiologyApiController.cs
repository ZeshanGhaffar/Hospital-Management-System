using Hospital.Shared.ViewModels.Radiology;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RadiologyApiController : ControllerBase
{
    private readonly IRadiologyService _radiologyService;

    public RadiologyApiController(IRadiologyService radiologyService)
    {
        _radiologyService = radiologyService;
    }

    [Authorize(Roles = "Radiologist,LabTechnician,Admin,Doctor")]
    [HttpGet("pending-orders")]
    public async Task<IActionResult> GetPendingOrders()
    {
        var result = await _radiologyService.GetPendingRadiologyOrdersAsync();
        return Ok(result);
    }

    [Authorize(Roles = "Radiologist,LabTechnician,Admin,Doctor")]
    [HttpGet("order-details/{id}")]
    public async Task<IActionResult> GetOrderDetails(int id)
    {
        var result = await _radiologyService.GetRadiologyOrderDetailsAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [Authorize(Roles = "Radiologist,Admin")]
    [HttpPost("upload-report")]
    public async Task<IActionResult> UploadReport([FromForm] UploadReportRequest request)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var success = await _radiologyService.UploadReportAndImageAsync(request, userId);
        if (!success) return BadRequest(new { success = false, message = "Failed to upload report." });

        return Ok(new { success = true, message = "Report and scan image uploaded successfully." });
    }

    [Authorize(Roles = "Radiologist,LabTechnician,Admin,Doctor")]
    [HttpGet("completed-history")]
    public async Task<IActionResult> GetCompletedHistory()
    {
        var result = await _radiologyService.GetCompletedRadiologyHistoryAsync();
        return Ok(result);
    }

    [Authorize(Roles = "Radiologist,LabTechnician,Admin,Doctor")]
    [HttpGet("print-report/{id}")]
    public async Task<IActionResult> GetPrintReport(int id)
    {
        var result = await _radiologyService.GetRadiologyReportForPrintAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }
}
