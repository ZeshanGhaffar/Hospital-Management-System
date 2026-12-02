using Hospital.Shared.DTO;
//using JwtAuth.Dtos;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using HospMSmvc.DTO;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AppointmentController : ControllerBase
{
    private readonly HospitalManagementSContext _context;
    private readonly IDoctorService _dservice;
    private readonly ISlotService _slotService;

    public AppointmentController(HospitalManagementSContext context, IDoctorService dservice, ISlotService slotService)
    {
        _context = context;
        _dservice = dservice;
        _slotService = slotService;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet("get")]
    public async Task<IActionResult> Appointments()
    {
        var appointments = await _context.appointment
       .Where(a => a.IsActive == true)
       .Include(a => a.Patient)
       .Include(a => a.Doctor)
       .ThenInclude(d => d.DoctorSpecializations)
       .ThenInclude(ds => ds.Specialization)
       .ToListAsync();

        return Ok(appointments);
    }


    //[Authorize(Roles = "Receptionist,Admin")]
    //[HttpPost("create")]
    //public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest obj)
    //{
    //    if (!ModelState.IsValid)
    //        return BadRequest(ModelState);

    //    try
    //    {
    //        var appointmentVM = await _dservice.CreateAppointmentAsync(obj);
    //        return Ok(appointmentVM);
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new
    //        {
    //            message = ex.Message,
    //            inner = ex.InnerException?.Message
    //        });
    //    }
    //}

    [Authorize(Roles = "Receptionist,Admin")]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest obj)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            // 1. Logged-in User ki ID Claims / JWT Token se extract karein
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("id")?.Value;

            int currentUserId = int.TryParse(userIdClaim, out int parsedId) ? parsedId : 1; // Fallback to 1 if parsing fails

            // 2. Service call main currentUserId pass karein
            var appointmentVM = await _dservice.CreateAppointmentAsync(obj, currentUserId);
            return Ok(appointmentVM);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message,
                inner = ex.InnerException?.Message
            });
        }
    }



    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var appointment = await _context.appointment
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.DoctorSpecializations)
                    .ThenInclude(ds => ds.Specialization) 
            .Include(a => a.ScheduleDetail)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null)
            return NotFound();

        return Ok(appointment);
    }

    [Authorize(Roles = "Admin,Doctor,Receptionist")]
    [HttpPut("update-status/{id}")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateAppointmentStatusRequest request)
    {
        var appointment = await _context.appointment.FindAsync(id);

        if (appointment == null)
            return NotFound();

        appointment.Status = request.Status;
        appointment.UpdatedAt = DateTime.Now;
        appointment.UpdatedBy = 1;

        await _context.SaveChangesAsync();
        return Ok(appointment);
    }


    [Authorize(Roles = "Receptionist, Admin")]
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await _context.appointment.FindAsync(id);

        if (appointment == null)
            return NotFound();

        // Soft delete
        appointment.IsActive = false;
        appointment.UpdatedAt = DateTime.Now;
        appointment.UpdatedBy = 1;

        await _context.SaveChangesAsync();
        return Ok();
    }





    //nenw (  extar functionality, jo tab hoti ha jab patient online appointment book kary)

    //[Authorize(Roles = "Admin,Receptionist")]
    //[HttpPost]
    //public async Task<IActionResult> LockSlot(LockSlotVM obj)
    //{
    //    var lockEntry = new SlotLock
    //    {
    //        ScheduleDetailId = obj.ScheduleDetailId,
    //        DoctorId = obj.DoctorId,
    //        PatientId = obj.PatientId,
    //        LockedAt = DateTime.Now,
    //        ExpiresAt = DateTime.Now.AddMinutes(5),
    //        IsConfirmed = false
    //    };

    //    _context.slotLocks.Add(lockEntry);
    //    await _context.SaveChangesAsync();

    //    return Ok(lockEntry.Id);
    //}
}
