using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    [HttpPost("generate-token")]
    public async Task<IActionResult> GenerateToken(int appointmentId, int doctorId, int patientId)
    {
        var token = await _queueService.GenerateTokenAsync(appointmentId, doctorId, patientId);
        return Ok(token);
    }

    [HttpPost("update-vitals")]
    public async Task<IActionResult> UpdateVitals([FromBody] VitalsEntryDto dto)
    {
        var res = await _queueService.UpdateVitalsAsync(dto);
        return res ? Ok() : BadRequest();
    }

    [HttpPost("update-status")]
    public async Task<IActionResult> UpdateStatus(int tokenId, QueueStatus status)
    {
        var res = await _queueService.UpdateStatusAsync(tokenId, status);
        return res ? Ok() : BadRequest();
    }

    [HttpGet("doctor-queue/{doctorId}")]
    public async Task<IActionResult> GetQueue(int doctorId)
    {
        var data = await _queueService.GetDoctorQueueAsync(doctorId, DateTime.Today);
        return Ok(data);
    }
}