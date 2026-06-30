//using JwtAuth.Data;
//using Hospital.Shared.Models;
//using JwtAuth.Services;
//using Microsoft.AspNetCore.Components.Forms;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Collections.Immutable;

//namespace JwtAuth.Controllers;

//[Route("api/[controller]")]
//[ApiController]
//public class TestController : ControllerBase
//{
//    private readonly HospitalManagementSContext _context;
//    private readonly IDoctorService _service;

//    public TestController(HospitalManagementSContext context, IDoctorService service)
//    {
//        _context = context;
//        _service = service;
//    }

//    [HttpGet("get")]
//    public async Task<IActionResult> GetSchedule()
//    {
//        var schedule = await _context.schedule.Include(s => s.Doctor).Include(s => s.ScheduleDetails).OrderByDescending(s => s.CreatedAt).ToListAsync();
//        return Ok(schedule);
//    }

//    [HttpGet("create")]
//    public async Task<IActionResult> CreateSchedule(sch)
//}
