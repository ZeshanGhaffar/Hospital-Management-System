using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using JwtAuth.Data;
using JwtAuth.Services.Implementations;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
//using JwtAuth.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;



namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ScheduleController : ControllerBase
{
    private readonly HospitalManagementSContext _context;
    private readonly IDoctorService _dservice;
    private readonly IScheduleService _scheduleService;

    public ScheduleController(HospitalManagementSContext context, IDoctorService dservice, IScheduleService scheduleService)
    {
        _context = context;
        _dservice = dservice;
        _scheduleService = scheduleService;
    }

    [Authorize(Roles = "Admin,Doctor,Receptionist")]
    [HttpGet("get")]
    public async Task<IActionResult> GetSchedules() 
    {

        //old

        //var schedules = await _context.schedule.Include(s => s.Doctor)
        //    .Include(s => s.ScheduleDetails).OrderBy(s => s.CreatedAt)
        //    .ToListAsync();

        //new
        var schedules = await _context.schedule
    .Include(s => s.Doctor)
    .Include(s => s.ScheduleDetails)
        .ThenInclude(d => d.ScheduleBreaks)
    .OrderBy(s => s.CreatedAt)
    .ToListAsync();

        return Ok(schedules); 
    }


    [Authorize(Roles = "Admin")]
    [HttpPost("createschedule")]
    public async Task<IActionResult> CreateSchedule(DoctorScheduleVM model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _scheduleService.CreateScheduleAsync(model);
            return Ok(new { message = "Saved Successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = ex.Message,
                detail = ex.InnerException?.Message,
                stackTrace = ex.StackTrace
            });
        }
    }



    [HttpGet("schedule-detail/{id}")]
    public async Task<IActionResult> GetScheduleDetail(int id)
    {
        var data = await _context.scheduleDetail
            .FirstOrDefaultAsync(x => x.Id == id);

        if (data == null)
            return NotFound();

        return Ok(data);
    }



    //( old but use in patient)
    [HttpGet("details-by-doctor/{doctorId}")]
    public async Task<IActionResult> GetByDoctor(int doctorId)
    {
        var schedules = await _context.schedule
            .Include(s => s.ScheduleDetails)
             .ThenInclude(d => d.ScheduleBreaks)  // new
            .Include(s => s.Doctor)
            .Where(s => s.DoctorId == doctorId)
            .OrderBy(s => s.CreatedAt)
            .ToListAsync();

        if (!schedules.Any())
        {
            return NotFound(new
            {
                message = "No schedules found for this doctor"
            });
        }

        return Ok(schedules);
    }



    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var schedule = await _context.schedule
            .Include(s => s.ScheduleDetails)
             .ThenInclude(d => d.ScheduleBreaks)  // new
            .Include(s => s.Doctor)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (schedule == null)
            return NotFound();

        return Ok(schedule);
    }

    //old

    //[HttpPut("{id}")]
    //public async Task<IActionResult> Update(int id, DoctorScheduleVM model)
    //{
    //    if (id != model.Id)
    //        return BadRequest("Id mismatch");

    //    var existing = await _context.schedule
    //        .Include(s => s.ScheduleDetails)
    //        .FirstOrDefaultAsync(s => s.Id == id);

    //    if (existing == null)
    //        return NotFound("Schedule not found");

    //    existing.Name = model.Name;
    //    existing.ScheduleType = model.ScheduleType;
    //    existing.IsActive = model.IsActive;

    //    await _context.SaveChangesAsync();

    //    return Ok(new
    //    {
    //        message = "Updated Successfully"
    //    });
    //}

    //new


    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, DoctorScheduleVM model)
    {
        if (id != model.Id)
            return BadRequest("Id mismatch");

        try
        {
            // ✅ Service ko call karo
            var updatedSchedule = await _scheduleService.UpdateScheduleAsync(id, model);

            return Ok(new
            {
                message = "Updated Successfully",
                scheduleId = updatedSchedule.Id,
                doctorId = updatedSchedule.DoctorId
            });
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }




    [HttpGet("history/{doctorId}")]
    public async Task<IActionResult> GetPastSchedules(int doctorId)
    {
        // Step 1: Doctor ke saare schedules fetch karo
        var schedules = await _context.schedule
            .Include(s => s.Doctor)
            .Include(s => s.ScheduleDetails)
             .ThenInclude(d => d.ScheduleBreaks) // new
            .Where(s => s.DoctorId == doctorId)
            .OrderBy(s => s.CreatedAt)
            .ToListAsync();

        // Step 2: Sirf past slots filter karo
       
        var pastSchedules = _scheduleService.GetPastSchedules(schedules);

        return Ok(pastSchedules);
    }
}
