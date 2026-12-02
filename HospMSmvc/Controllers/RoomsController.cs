using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin")]
public class RoomsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public RoomsController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var rooms = await client.GetFromJsonAsync<List<Room>>("Rooms") ?? new();
        return View(rooms);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDepartmentsAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Room room)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Rooms", room);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        await LoadDepartmentsAsync();
        ModelState.AddModelError("", "Failed to save room.");
        return View(room);
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var room = await client.GetFromJsonAsync<Room>($"Rooms/{id}");
        if (room == null) return NotFound();

        await LoadDepartmentsAsync();
        return View(room);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Room room)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Rooms/{room.Id}", room);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        await LoadDepartmentsAsync();
        ModelState.AddModelError("", "Failed to update room.");
        return View(room);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"Rooms/{id}");
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartmentsAsync()
    {
        var client = _httpClientFactory.CreateClient("API");

        // Yahan endpoint path ko "Department/get" update kar dein
        var depts = await client.GetFromJsonAsync<List<Department>>("Department/get") ?? new();

        ViewBag.Departments = new SelectList(depts, "Id", "Name");
    }
}