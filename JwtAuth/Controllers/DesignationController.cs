using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class DesignationController : ControllerBase
{
    private readonly IDesignationService _service;

    public DesignationController(IDesignationService service)
    {
        _service = service;
    }

    [HttpGet("get")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllActiveAsync();
        return Ok(result);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Designation designation)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 1 : int.Parse(userIdHeader);

        var result = await _service.CreateAsync(designation, userId);
        return Ok(result);
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Designation designation)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 1 : int.Parse(userIdHeader);

        var result = await _service.UpdateAsync(id, designation, userId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int userId = string.IsNullOrEmpty(userIdHeader) ? 1 : int.Parse(userIdHeader);

        var result = await _service.DeleteAsync(id, userId);
        if (!result) return NotFound();
        return Ok(new { success = true, message = "Designation deleted successfully." });
    }
}
