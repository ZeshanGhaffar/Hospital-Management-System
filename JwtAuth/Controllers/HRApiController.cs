using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Twilio.Rest.Intelligence.V3.ConfigurationResource;


namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HRApiController : ControllerBase
{
    private readonly IHRService _hrService;
    private readonly HospitalManagementSContext _context;

    public HRApiController(IHRService hrService, HospitalManagementSContext context)
    {
        _hrService = hrService;
        _context = context;
    }

    [HttpGet("rosters")]
    public async Task<IActionResult> GetRosters(DateTime date)
    {
        var data = await _hrService.GetRostersAsync(date);
        return Ok(data);
    }

    [HttpPost("assign-roster")]
    public async Task<IActionResult> AssignRoster([FromBody] DutyRoster roster)
    {
        var result = await _hrService.AssignRosterAsync(roster);
        return Ok(result);
    }

    [HttpGet("attendance")]
    public async Task<IActionResult> GetAttendance(DateTime date)
    {
        var data = await _hrService.GetAttendanceReportAsync(date);
        return Ok(data);
    }

    [HttpPost("mark-attendance")]
    public async Task<IActionResult> MarkAttendance([FromBody] StaffAttendance attendance)
    {
        var result = await _hrService.MarkAttendanceAsync(attendance);
        return Ok(result);
    }

    [HttpPost("generate-payroll")]
    public async Task<IActionResult> GeneratePayroll([FromQuery] int staffId, int month, int year, decimal basicSalary, decimal allowances, decimal deductions)
    {
        var result = await _hrService.CalculateAndGeneratePayrollAsync(staffId, month, year, basicSalary, allowances, deductions);
        return Ok(result);
    }


    //[HttpGet("staff-lookup")]
    //public async Task<IActionResult> GetStaffLookup()
    //{
    //    // Agar aapke paas staff/doctor ka table alag hai, toh wahan se fetch karein:
    //    var staffList = await _context.doctor // Ya _context.Staff agar alag table hai
    //        .Select(s => new { Id = s.Id, Name = s.Name })
    //        .ToListAsync();

    //    return Ok(staffList);
    //}

    [HttpGet("staff-lookup")]
    public async Task<IActionResult> GetStaffLookup()
    {
        var staffLookupList = new List<object>();

        // 1. Fetch Doctors from 'doctor' table
        if (_context.doctor != null)
        {
            var doctors = await _context.doctor
                .Select(d => new {
                    Id = d.Id,
                    Name = d.Name + " (Doctor)"
                })
                .ToListAsync();
            staffLookupList.AddRange(doctors);
        }

        // 2. Fetch Nurses from 'Nurse' table
        if (_context.nurse != null)
        {
            var nurses = await _context.nurse
                .Select(n => new {
                    Id = n.Id,
                    Name = n.Name + " (Nurse)"
                })
                .ToListAsync();
            staffLookupList.AddRange(nurses);
        }

        // 3. Fetch General Staff from 'StaffMember' table
        if (_context.staffMember != null)
        {
            var otherStaff = await _context.staffMember
                .Select(s => new {
                    Id = s.Id,
                    Name = s.Name + " (Staff)"
                })
                .ToListAsync();
            staffLookupList.AddRange(otherStaff);
        }

        return Ok(staffLookupList);
    }

    [HttpGet("payrolls")]
    public async Task<IActionResult> GetPayrolls()
    {
        var payrolls = await _context.StaffPayrolls
            .OrderByDescending(p => p.Id)
            .ToListAsync();
        return Ok(payrolls);
    }
}