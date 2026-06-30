using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;


[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class StaffController : ControllerBase
{
    private readonly IStaffService _service;

    public StaffController(IStaffService service)
    {
        _service = service;
    }

    [HttpGet("get")]
    public async Task<IActionResult> GetAll()
    {
        var staff = await _service.GetAllAsync();
        return Ok(staff);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var staff = await _service.GetByIdAsync(id);
        if (staff == null) return NotFound();
        return Ok(staff);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(StaffMember staff)
    {
        var staffIdHeader = Request.Headers["StaffId"].FirstOrDefault();
        var userId = string.IsNullOrEmpty(staffIdHeader) ? 0 : int.Parse(staffIdHeader);

        var created = await _service.CreateAsync(staff, userId);
        return Ok(created);
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, StaffMember staff)
    {
        var userId = int.Parse(User.FindFirst("UserId").Value);
        var updated = await _service.UpdateAsync(id, staff, userId);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return Ok();
    }
}
