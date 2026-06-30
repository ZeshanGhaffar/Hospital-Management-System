using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.User;
using HospMSmvc.DTO;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }


    [Authorize(Roles = "Admin")]
    [HttpGet("users")]
    public IActionResult GetUsers() => Ok(_authService.GetUsers());



    [Authorize(Roles = "Admin")]
    [HttpPut("toggle-status/{id}")]
    public IActionResult ToggleStatus(int id)
    {
        var result = _authService.ToggleStatus(id);
        if (result == null) return NotFound();
        return Ok(result);
    }


    [Authorize(Roles = "Admin")]
    [HttpDelete("delete-user/{id}")]
    public IActionResult DeleteUser(int id)
    {
        var result = _authService.DeleteUser(id);
        if (!result) return NotFound();
        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("register")]
    public IActionResult Register([FromBody] Register register)
    {
        var result = _authService.Register(register);
        if (result.StartsWith("User already")) return BadRequest(result);
        return Ok(result);
    }


    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest login)
    {
        var result = _authService.Login(login);
        if (result == null) return Unauthorized("Invalid Username or Password");
        return Ok(result);
    }
}
