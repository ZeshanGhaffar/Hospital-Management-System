using Hospital.Shared.Models;
using JwtAuth.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace JwtAuth.Controllers;


[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class ShiftController : ControllerBase
{
    private readonly HospitalManagementSContext _context;

    public ShiftController(HospitalManagementSContext context)
    {
        _context = context;
    }

    [HttpGet("get")]
    public async Task<IActionResult> GetAll()
    {
        var shifts = await _context.shift
            .Where(s => s.IsActive)
            .ToListAsync();
        return Ok(shifts);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var shift = await _context.shift.FindAsync(id);
        if (shift == null) return NotFound();
        return Ok(shift);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(Shift shift)
    {
        shift.IsActive = true;
        shift.CreatedAt = DateTime.Now;

        _context.shift.Add(shift);
        await _context.SaveChangesAsync();
        return Ok(shift);
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, Shift shift)
    {
        var existing = await _context.shift.FindAsync(id);
        if (existing == null) return NotFound();

        existing.ShiftName = shift.ShiftName;
        existing.StartTime = shift.StartTime;
        existing.EndTime = shift.EndTime;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var shift = await _context.shift.FindAsync(id);
        if (shift == null) return NotFound();

        // Check karo koi Staff is Shift mein assigned to nahi
        var inUse = await _context.staffMember.AnyAsync(s => s.ShiftId == id);
        if (inUse)
            return BadRequest("Cannot delete — Shift is assigned to staff members.");

        shift.IsActive = false;
        await _context.SaveChangesAsync();
        return Ok();
    }
}
