using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Nurse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;



[Authorize(Roles = "Nurse,Admin")]
public class NurseController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public NurseController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Nurse/get");
        var nurses = await response.Content.ReadFromJsonAsync<List<Nurse>>() ?? new();
        return View(nurses);
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var staffId = HttpContext.Session.GetInt32("StaffId") ?? 0;  

        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Nurse/today-appointments?nurseStaffId={staffId}");  
        var appointments = await response.Content.ReadFromJsonAsync<List<NurseAppointmentVM>>() ?? new();
        return View(appointments);
    }

    [HttpGet]
    public IActionResult EnterVitals(int appointmentId, int patientId)
    {
        ViewBag.AppointmentId = appointmentId;
        ViewBag.PatientId = patientId;
        return View();
    }

    //[HttpPost]
    //public async Task<IActionResult> SaveVisit([FromBody] Visit visit)
    //{
    //    var client = _httpClientFactory.CreateClient("API");
    //    var response = await client.PostAsJsonAsync("Nurse/save-visit", visit);
    //    if (!response.IsSuccessStatusCode) return BadRequest();
    //    var result = await response.Content.ReadFromJsonAsync<Visit>();
    //    return Ok(result);
    //}

    //[HttpPost]
    //public async Task<IActionResult> SaveVitals([FromBody] Vitals vitals)
    //{
    //    var client = _httpClientFactory.CreateClient("API");
    //    var response = await client.PostAsJsonAsync("Nurse/save-vitals", vitals);
    //    if (!response.IsSuccessStatusCode) return BadRequest();
    //    var result = await response.Content.ReadFromJsonAsync<Vitals>();
    //    return Ok(result);
    //}

    [HttpPost]
    public async Task<IActionResult> SaveVisit([FromBody] Visit visit)
    {
        // Model validation errors check karein
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new { Message = "Model Binding Error", Errors = errors });
        }

        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Nurse/save-visit", visit);

        if (!response.IsSuccessStatusCode)
        {
            var apiError = await response.Content.ReadAsStringAsync();
            return StatusCode((int)response.StatusCode, apiError);
        }

        var result = await response.Content.ReadFromJsonAsync<Visit>();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> SaveVitals([FromBody] Vitals vitals)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Nurse/save-vitals", vitals);
        if (!response.IsSuccessStatusCode) return BadRequest();

        var result = await response.Content.ReadFromJsonAsync<Vitals>();
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> ActiveVisits()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Nurse/active-visits");

        if (!response.IsSuccessStatusCode)
        {
            return View(new List<Visit>());
        }

        var visits = await response.Content.ReadFromJsonAsync<List<Visit>>() ?? new();
        return View(visits);
    }
}
