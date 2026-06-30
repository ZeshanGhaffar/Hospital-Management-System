using Hospital.Shared.Models;
using JwtAuth.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Controllers;


[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class RoleController : ControllerBase
{
    private readonly HospitalManagementSContext _context;

    public RoleController(HospitalManagementSContext context)
    {
        _context = context;
    }

    [HttpGet("get")]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _context.role.ToListAsync();
        return Ok(roles);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var role = await _context.role.FindAsync(id);
        if (role == null) return NotFound();
        return Ok(role);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(Role role)
    {
        var exists = await _context.role
            .AnyAsync(r => r.RoleName.ToLower() == role.RoleName.ToLower());

        if (exists)
            return BadRequest("Role already exists.");

        _context.role.Add(role);
        await _context.SaveChangesAsync();
        return Ok(role);
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, Role role)
    {
        var existing = await _context.role.FindAsync(id);
        if (existing == null) return NotFound();

        existing.RoleName = role.RoleName;
        existing.Description = role.Description;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _context.role.FindAsync(id);
        if (role == null) return NotFound();

        // Check karo koi User is Role ko use to nahi kar raha
        var inUse = await _context.user.AnyAsync(u => u.Role == role.RoleName);
        if (inUse)
            return BadRequest("Cannot delete — Role is assigned to users.");

        _context.role.Remove(role);
        await _context.SaveChangesAsync();
        return Ok();
    }
}