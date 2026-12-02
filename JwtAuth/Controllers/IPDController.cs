using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class IPDController : ControllerBase
{
    private readonly IIPDService _ipdService;
    public IPDController(IIPDService ipdService) => _ipdService = ipdService;

    [HttpGet("admissions")]
    public async Task<IActionResult> GetAllAdmissions() => Ok(await _ipdService.GetAllAdmissionsAsync());

    [HttpGet("admission/{id}")]
    public async Task<IActionResult> GetAdmission(int id)
    {
        var adm = await _ipdService.GetAdmissionByIdAsync(id);
        if (adm == null) return NotFound();
        return Ok(adm);
    }

    [HttpPost("admit")]
    public async Task<IActionResult> AdmitPatient([FromBody] IPDAdmission admission)
    {
        var success = await _ipdService.AdmitPatientAsync(admission);
        if (!success) return BadRequest("Room is not available or admission failed.");
        return Ok(new { message = "Patient admitted successfully." });
    }

    [HttpPost("chart")]
    public async Task<IActionResult> AddChart([FromBody] IPDChart chart)
    {
        var success = await _ipdService.UpdateChartAsync(chart);
        if (!success) return BadRequest("Failed to save nursing notes.");
        return Ok(new { message = "Nursing chart updated successfully." });
    }

    [HttpGet("charts/{admissionId}")]
    public async Task<IActionResult> GetCharts(int admissionId) =>
        Ok(await _ipdService.GetChartsByAdmissionIdAsync(admissionId));

    [HttpPost("discharge/{id}")]
    public async Task<IActionResult> Discharge(int id, [FromBody] string dischargeSummary)
    {
        var success = await _ipdService.DischargePatientAsync(id, dischargeSummary);
        if (!success) return NotFound();
        return Ok(new { message = "Patient discharged successfully." });
    }
}