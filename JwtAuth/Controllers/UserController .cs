using JwtAuth.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Controllers;


[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly HospitalManagementSContext _context;

    public UserController(HospitalManagementSContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpGet("get-users")]
    public IActionResult GetUsers()
    {
        return Ok(_context.user.ToList());
    }
}
