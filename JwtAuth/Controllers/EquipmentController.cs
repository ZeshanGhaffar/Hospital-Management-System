using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class EquipmentController : ControllerBase
{
    private readonly IEquipmentService _equipmentService;
    public EquipmentController(IEquipmentService equipmentService) => _equipmentService = equipmentService;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _equipmentService.GetAllEquipmentsAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var eq = await _equipmentService.GetEquipmentByIdAsync(id);
        if (eq == null) return NotFound();
        return Ok(eq);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Equipment equipment)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var success = await _equipmentService.CreateEquipmentAsync(equipment);
        if (!success) return BadRequest("Failed to create equipment.");
        return Ok(new { message = "Equipment created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Equipment equipment)
    {
        if (id != equipment.Id) return BadRequest();
        var success = await _equipmentService.UpdateEquipmentAsync(equipment);
        if (!success) return NotFound();
        return Ok(new { message = "Equipment updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _equipmentService.DeleteEquipmentAsync(id);
        if (!success) return NotFound();
        return Ok(new { message = "Equipment deleted successfully" });
    }
}
