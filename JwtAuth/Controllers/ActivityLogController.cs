using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;


[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class ActivityLogController : ControllerBase
{
    private readonly IActivityLogService _service;

    public ActivityLogController(IActivityLogService service)
    {
        _service = service;
    }

    [HttpGet("get")]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _service.GetAllAsync();
        return Ok(logs);
    }

    [HttpGet("get-by-user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var logs = await _service.GetByUserAsync(userId);
        return Ok(logs);
    }
}