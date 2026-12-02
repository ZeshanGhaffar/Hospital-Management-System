using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin")]
public class EquipmentController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public EquipmentController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var equipments = await client.GetFromJsonAsync<List<Equipment>>("Equipment") ?? new();
        return View(equipments);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDepartmentsAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Equipment equipment)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Equipment", equipment);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        await LoadDepartmentsAsync();
        ModelState.AddModelError("", "Failed to save equipment.");
        return View(equipment);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var eq = await client.GetFromJsonAsync<Equipment>($"Equipment/{id}");
        if (eq == null) return NotFound();

        await LoadDepartmentsAsync();
        return View(eq);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Equipment equipment)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Equipment/{equipment.Id}", equipment);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        await LoadDepartmentsAsync();
        ModelState.AddModelError("", "Failed to update equipment.");
        return View(equipment);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"Equipment/{id}");
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartmentsAsync()
    {
        var client = _httpClientFactory.CreateClient("API");
        var depts = await client.GetFromJsonAsync<List<Department>>("Department/get") ?? new();
        ViewBag.Departments = new SelectList(depts, "Id", "Name");
    }
}