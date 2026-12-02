using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Department;
using Hospital.Shared.ViewModels.Specialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;

public class SpecializationController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public SpecializationController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }



    //new
    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Specialization/get");
        var specs = await response.Content.ReadFromJsonAsync<List<SpecializationListVM>>() ?? new();

        return View(specs);
    }


    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Specialization/details/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var data = await response.Content
            .ReadFromJsonAsync<SpecializationDetailsVM>();

        return View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var client = _httpClientFactory.CreateClient("API");
        var deptResponse = await client.GetAsync("Department/get");
        var departments = await deptResponse.Content.ReadFromJsonAsync<List<DepartmentListVM>>() ?? new();

        ViewBag.Departments = departments;
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(Specialization spec)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Specialization/create", spec);
        if (!response.IsSuccessStatusCode) return BadRequest("Failed");
        return RedirectToAction("Index");
    }


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Specialization/details/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var data = await response.Content.ReadFromJsonAsync<SpecializationDetailsVM>();

        // SpecializationListVM ko Specialization model mein convert karo
        var spec = new Specialization
        {
            Id = data.Spec.Id,
            Name = data.Spec.Name,
            Description = data.Spec.Description,
            IsActive = data.Spec.IsActive
        };

        return View(spec);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Specialization spec)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Specialization/update/{id}", spec);
        if (!response.IsSuccessStatusCode) return BadRequest("Failed");
        return RedirectToAction("Index");
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"Specialization/delete/{id}");
        if (!response.IsSuccessStatusCode) return BadRequest("Failed");
        return Ok();
    }

    //[HttpGet]
    //public async Task<IActionResult> GetSpecializations()
    //{
    //    var client = _httpClientFactory.CreateClient("API");
    //    var response = await client.GetAsync("Specialization/get");
    //    var specializations = await response.Content
    //        .ReadFromJsonAsync<List<Specialization>>() ?? new();
    //    return Json(specializations);
    //}

    [HttpGet]
    public async Task<IActionResult> GetSpecializations()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Specialization/get");

        if (!response.IsSuccessStatusCode)
            return Json(new List<Specialization>()); // Agar API fail ho toh khali list bhej dein

        var contentStream = await response.Content.ReadAsStreamAsync();

        // Check : stream khali toh nahi hai
        if (contentStream.Length == 0)
            return Json(new List<Specialization>());

        var specializations = await System.Text.Json.JsonSerializer.DeserializeAsync<List<Specialization>>(contentStream, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<Specialization>();

        return Json(specializations);
    }

    
}
