using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin")]
public class DesignationController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DesignationController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Designation/get");
        var list = await response.Content.ReadFromJsonAsync<List<Designation>>() ?? new();
        return View(list);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return PartialView("_CreatePartial", new Designation());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Designation designation)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("Designation/create", designation);
        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("Designation create nahi ho saka.");
        }
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Designation/details/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var data = await response.Content.ReadFromJsonAsync<Designation>();
        return PartialView("_EditPartial", data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Designation designation)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PutAsJsonAsync($"Designation/update/{id}", designation);
        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("Update fail ho gaya.");
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.DeleteAsync($"Designation/delete/{id}");
        if (response.IsSuccessStatusCode)
        {
            return Json(new { success = true, message = "Designation delete ho gaya." });
        }
        return Json(new { success = false, message = "Delete nahi ho saka." });
    }
}
