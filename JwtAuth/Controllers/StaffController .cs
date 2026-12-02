
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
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
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var staff = await _service.GetByIdAsync(id);
        if (staff == null) return NotFound();
        return Ok(staff);
    }



    [HttpGet("doctor-staff")]
    public async Task<IActionResult> GetDoctorStaff()
    {
        var result = await _service.GetDoctorStaffAsync();

        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] StaffMember staff)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        var userId = string.IsNullOrEmpty(userIdHeader) ? 1 : int.Parse(userIdHeader);

        var result = await _service.CreateAsync(staff, userId);
        return Ok(result);
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] StaffMember staff)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        var userId = string.IsNullOrEmpty(userIdHeader) ? 1 : int.Parse(userIdHeader);

        var result = await _service.UpdateAsync(id, staff, userId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "User is not authenticated."
                });
            }

            int userId = int.Parse(userIdClaim);

            var result = await _service.DeleteAsync(id, userId);

            if (!result)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Staff not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Staff deleted successfully."
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }
}