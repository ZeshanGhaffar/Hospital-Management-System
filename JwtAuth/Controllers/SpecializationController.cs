using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Controllers;



[Route("api/[controller]")]
[ApiController]
public class SpecializationController : ControllerBase
{
    private readonly ISpecializationService _service;

    public SpecializationController(ISpecializationService service)
    {
        _service = service;
    }


    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist,Accountant")]
    [HttpGet("get")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }


    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist,Accountant")]
    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }


    [Authorize(Roles = "Admin")]
    [HttpPost("create")]
    public async Task<IActionResult> Create(Specialization spec)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateAsync(spec);
        return Ok(result);
    }


    [Authorize(Roles = "Admin")]
    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, Specialization spec)
    {
        var result = await _service.UpdateAsync(id, spec);
        if (result == null) return NotFound();
        return Ok(result);
    }


    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result) return NotFound();
        return Ok();
    }


    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist,Accountant")]
    [HttpGet("get-by-department/{departmentId}")]
    public async Task<IActionResult> GetByDepartment(int departmentId)
    {
        var result = await _service.GetByDepartmentAsync(departmentId);
        return Ok(result);
    }
}





//old
//[HttpGet("get")]
//public async Task<IActionResult> GetSpecializations()
//{

// var specs = await _context.specialization
//.Where(s => s.IsActive == true)
//.Select(s => new
//{
//    id = s.Id,
//    name = s.Name   // 🔥 IMPORTANT FIX
//})
//.ToListAsync();

//    return Ok(specs);
//}