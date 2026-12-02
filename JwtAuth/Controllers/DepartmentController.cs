using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentController(IDepartmentService service)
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
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpGet("get-by-id/{id}")]
    public async Task<IActionResult> GetForEdit(int id)
    {
        var result = await _service.GetForEditAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    
    [Authorize(Roles = "Admin")]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Department dept)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        var userId = string.IsNullOrEmpty(userIdHeader) ? 1 : int.Parse(userIdHeader);

        var result = await _service.CreateAsync(dept, userId);
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Department dept)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        var userId = string.IsNullOrEmpty(userIdHeader) ? 1 : int.Parse(userIdHeader);

        var result = await _service.UpdateAsync(id, dept, userId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result)
            return BadRequest("Cannot delete — Department has doctors assigned or not found.");
        return Ok();
    }
}
