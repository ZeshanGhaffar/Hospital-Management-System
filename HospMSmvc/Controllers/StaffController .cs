using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;



[Authorize(Roles = "Admin")]
public class StaffController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public StaffController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Staff/get");
        var staff = await response.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();
        return View(staff);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Staff/details/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();
        var staff = await response.Content.ReadFromJsonAsync<StaffMember>();
        return View(staff);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var client = _httpClientFactory.CreateClient("API");

        // ✅ Doctors
        var doctorsResponse = await client.GetAsync("Doctor/get");
        var doctors = await doctorsResponse.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();

        // ✅ Shifts — alag response object use karo
        var shiftsResponse = await client.GetAsync("Shift/get");
        var shifts = await shiftsResponse.Content.ReadFromJsonAsync<List<Shift>>() ?? new();

        ViewBag.Doctors = doctors;
        ViewBag.Shifts = shifts;

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(StaffMember staff)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Staff/create", staff);
        if (!response.IsSuccessStatusCode) return BadRequest();
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Staff/details/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();
        var staff = await response.Content.ReadFromJsonAsync<StaffMember>();
        return View(staff);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, StaffMember staff)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Staff/update/{id}", staff);
        if (!response.IsSuccessStatusCode) return BadRequest();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"Staff/delete/{id}");
        if (!response.IsSuccessStatusCode) return BadRequest();
        return RedirectToAction("Index");
    }
}
