using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;


[Authorize(Roles = "Admin")]
public class ShiftController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ShiftController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Shift/get");
        var shifts = await response.Content.ReadFromJsonAsync<List<Shift>>() ?? new();
        return View(shifts);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Shift shift)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Shift/create", shift);

        if (!response.IsSuccessStatusCode)
            return BadRequest("Create failed");

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Shift/details/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var shift = System.Text.Json.JsonSerializer.Deserialize<Shift>(
            json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(shift);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Shift shift)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Shift/update/{id}", shift);

        if (!response.IsSuccessStatusCode) return BadRequest("Update failed");
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"Shift/delete/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            return BadRequest(error);
        }

        return Ok();
    }
}
