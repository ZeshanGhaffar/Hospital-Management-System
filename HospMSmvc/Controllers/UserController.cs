using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.User;
using HospMSmvc.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;


[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UserController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Auth/users");
        var users = await response.Content
            .ReadFromJsonAsync<List<UserListVM>>() ?? new();
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        // Doctors aur Staff list load karo
        var client = _httpClientFactory.CreateClient("API");

        var doctorsResponse = await client.GetAsync("Doctor/get");
        var doctors = await doctorsResponse.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();


        var staffResponse = await client.GetAsync("Staff/get");
        var staff = await staffResponse.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

        var rolesResponse = await client.GetAsync("Role/get");
        var roles = await rolesResponse.Content.ReadFromJsonAsync<List<Role>>() ?? new();

        ViewBag.Doctors = doctors;
        ViewBag.Staff = staff;
        ViewBag.Roles = roles;

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserVM vm)
    {
        var client = _httpClientFactory.CreateClient("API");

        var register = new Register
        {
            UserLoginName = vm.UserLoginName,
            Email = vm.Email,
            Password = vm.Password,
            ConfirmPassword = vm.Password,
            Role = vm.Role,
            //StaffId = vm.StaffId,
            //DoctorId = vm.DoctorId

            StaffId = vm.Role == "Doctor" ? null : vm.StaffId,
            DoctorId = vm.Role == "Doctor" ? vm.DoctorId : null
        };

        var response = await client.PostAsJsonAsync("Auth/register", register);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Registration Failed: {error}");

            // 🟢 FIX: Teeno dropdown lists reload karein
            var doctorsResponse = await client.GetAsync("Doctor/get");
            ViewBag.Doctors = await doctorsResponse.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();

            var staffResponse = await client.GetAsync("Staff/get");
            ViewBag.Staff = await staffResponse.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

            var rolesResponse = await client.GetAsync("Role/get");
            ViewBag.Roles = await rolesResponse.Content.ReadFromJsonAsync<List<Role>>() ?? new();
            return View(vm);
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        await client.PutAsJsonAsync($"Auth/toggle-status/{id}", new { });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        await client.DeleteAsync($"Auth/delete-user/{id}");
        return Ok();
    }
}