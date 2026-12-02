using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Department;
using Hospital.Shared.ViewModels.Staff;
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
        var staff = await response.Content.ReadFromJsonAsync<List<StaffListVM>>() ?? new();   //new
        return View(staff);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Staff/details/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }
        var staff = await response.Content.ReadFromJsonAsync<StaffMember>();
        await PopulateDepartmentsAndShifts();   //new
        

        return View(staff);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var client = _httpClientFactory.CreateClient("API");

        var shiftsResponse = await client.GetAsync("Shift/get");
        var shifts = await shiftsResponse.Content.ReadFromJsonAsync<List<Shift>>() ?? new();

        ViewBag.Shifts = shifts;

        await PopulateDepartmentsAndShifts();
        

        return View();
    }


    [HttpPost]
    public async Task<IActionResult> Create(StaffMember staff)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;       //new
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());   //new

        var response = await client.PostAsJsonAsync("Staff/create", staff);
        if (!response.IsSuccessStatusCode)
        {
            await PopulateDepartmentsAndShifts(); //new
            return BadRequest();
        }
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Staff/details/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var json = await response.Content.ReadAsStringAsync();

        var staff = System.Text.Json.JsonSerializer.Deserialize<StaffMember>(
                json,
                new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        await PopulateDepartmentsAndShifts();

        return View(staff);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, StaffMember staff)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;   //new
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());  //new


        var response = await client.PutAsJsonAsync($"Staff/update/{id}", staff);
        if (!response.IsSuccessStatusCode)
        {
            await PopulateDepartmentsAndShifts();  //new
            return BadRequest("Update failed"); 
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.DeleteAsync($"Staff/delete/{id}");

        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, content);
        }

        return Content(content, "application/json");
    }


    //new
    // Helper method
    private async Task PopulateDepartmentsAndShifts()
    {
        var client = _httpClientFactory.CreateClient("API");

        var deptResponse = await client.GetAsync("Department/get");
        var departments = await deptResponse.Content.ReadFromJsonAsync<List<DepartmentListVM>>() ?? new();

        var shiftResponse = await client.GetAsync("Shift/get");
        var shifts = await shiftResponse.Content.ReadFromJsonAsync<List<Shift>>() ?? new();

        var desigResponse = await client.GetAsync("Designation/get");
        var designations = await desigResponse.Content.ReadFromJsonAsync<List<Designation>>() ?? new();

        ViewBag.Departments = departments;
        ViewBag.Shifts = shifts;
        ViewBag.Designations = designations;
    }
}
