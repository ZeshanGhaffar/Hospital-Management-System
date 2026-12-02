using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Department;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin")]
public class DepartmentController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DepartmentController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Department/get");
        var departments = await response.Content.ReadFromJsonAsync<List<DepartmentListVM>>() ?? new();

        return View(departments);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Department/details/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }
        var json = await response.Content.ReadAsStringAsync();
        var data = System.Text.Json.JsonSerializer.Deserialize<DepartmentDetailsVM>(json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var client = _httpClientFactory.CreateClient("API");

        // Fetch Doctors
        var doctorsResponse = await client.GetAsync("Doctor/get");
        ViewBag.Doctors = await doctorsResponse.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();

        // FETCH STAFF MEMBERS FOR ADMINISTRATIVE HEAD SELECTION
        var staffResponse = await client.GetAsync("Staff/get");
        ViewBag.StaffMembers = await staffResponse.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Department dept)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("Department/create", dept);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);

            var doctorsResponse = await client.GetAsync("Doctor/get");
            ViewBag.Doctors = await doctorsResponse.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();

            var staffResponse = await client.GetAsync("Staff/get");
            ViewBag.StaffMembers = await staffResponse.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

            return View(dept);
        }
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        //  Aap ke existing API route ("get-by-id") par call
        var deptResponse = await client.GetAsync($"Department/get-by-id/{id}");
        if (!deptResponse.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var dept = await deptResponse.Content.ReadFromJsonAsync<DepartmentEditVM>();

        // Dropdowns List
        var doctorsResponse = await client.GetAsync("Doctor/get");
        ViewBag.Doctors = await doctorsResponse.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();

        var staffResponse = await client.GetAsync("Staff/get");
        ViewBag.StaffMembers = await staffResponse.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

        return View(dept);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, DepartmentEditVM dept)
    {
        var client = _httpClientFactory.CreateClient("API");

        if (!ModelState.IsValid)
        {
            // Reload ViewBag data if model state is invalid
            var doctorsResp = await client.GetAsync("Doctor/get");
            ViewBag.Doctors = await doctorsResp.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();

            var staffResp = await client.GetAsync("Staff/get");
            ViewBag.StaffMembers = await staffResp.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

            return View(dept);
        }

        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        // Send update request to Backend API
        var response = await client.PutAsJsonAsync($"Department/update/{id}", dept);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to update department.");

            var doctorsResp = await client.GetAsync("Doctor/get");
            ViewBag.Doctors = await doctorsResp.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();

            var staffResp = await client.GetAsync("Staff/get");
            ViewBag.StaffMembers = await staffResp.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

            return View(dept);
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"Department/delete/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            return BadRequest(error);
        }
        return Ok();
    }
}