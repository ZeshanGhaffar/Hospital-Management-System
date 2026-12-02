using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    public RoomsController(IRoomService roomService) => _roomService = roomService;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _roomService.GetAllRoomsAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var room = await _roomService.GetRoomByIdAsync(id);
        if (room == null) return NotFound();
        return Ok(room);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Room room)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var success = await _roomService.CreateRoomAsync(room);
        if (!success) return BadRequest("Failed to create room.");
        return Ok(new { message = "Room created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Room room)
    {
        if (id != room.Id) return BadRequest();
        var success = await _roomService.UpdateRoomAsync(room);
        if (!success) return NotFound();
        return Ok(new { message = "Room updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _roomService.DeleteRoomAsync(id);
        if (!success) return NotFound();
        return Ok(new { message = "Room deleted successfully" });
    }
}