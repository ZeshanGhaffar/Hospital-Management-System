using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NurseController : ControllerBase
{
    private readonly INurseService _nurseService;

    public NurseController(INurseService nurseService)
    {
        _nurseService = nurseService;
    }

    [Authorize(Roles = "Nurse,Admin, Doctor")]
    [HttpGet("get")]
    public async Task<IActionResult> GetAll()
    {
        var nurses = await _nurseService.GetAllAsync();
        return Ok(nurses);
    }

    [Authorize(Roles = "Nurse,Admin")]
    [HttpGet("today-appointments")]
    public async Task<IActionResult> GetTodayAppointments(int nurseStaffId)
    {
        var result = await _nurseService.GetTodayAppointmentsAsync(nurseStaffId);
        return Ok(result);
    }

    //[Authorize(Roles = "Nurse,Admin")]
    //[HttpPost("save-vitals")]
    //public async Task<IActionResult> SaveVitals([FromBody] Vitals vitals)
    //{
    //    var result = await _nurseService.SaveVitalsAsync(vitals);
    //    return Ok(result);
    //}

    //[Authorize(Roles = "Nurse,Admin")]
    //[HttpPost("save-visit")]
    //public async Task<IActionResult> SaveVisit([FromBody] Visit visit)
    //{
    //    var result = await _nurseService.SaveVisitAsync(visit);
    //    return Ok(result);
    //}

    [HttpPost("save-visit")]
    public async Task<IActionResult> SaveVisit([FromBody] Visit visit)
    {
        var result = await _nurseService.SaveVisitAsync(visit);
        return Ok(result);
    }

    [HttpPost("save-vitals")]
    public async Task<IActionResult> SaveVitals([FromBody] Vitals vitals)
    {
        var result = await _nurseService.SaveVitalsAsync(vitals);
        return Ok(result);
    }

    [Authorize(Roles = "Nurse,Admin,Doctor")]
    [HttpGet("active-visits")]
    public async Task<IActionResult> GetActiveVisits()
    {
        var activeVisits = await _nurseService.GetActiveVisitsAsync(); 
        return Ok(activeVisits);
    }
}