using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin,Doctor,Nurse")]
public class IPDController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public IPDController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    // 1. Get All Admissions
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var admissions = await client.GetFromJsonAsync<List<IPDAdmission>>("IPD/admissions") ?? new();
        return View(admissions);
    }

    // 2. Admit Patient (GET)
    [HttpGet]
    public async Task<IActionResult> Admit()
    {
        await LoadDropdownsAsync();
        return View(new IPDAdmission());
    }

    // 3. Admit Patient (POST)
    [HttpPost]
    public async Task<IActionResult> Admit(IPDAdmission admission)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("IPD/admit", admission);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        await LoadDropdownsAsync();
        ModelState.AddModelError("", "Admission failed. Please check room availability or input fields.");
        return View(admission);
    }

    // 4. IPD Nursing Notes, Vitals & MAR Charting (GET)
    [HttpGet]
    public async Task<IActionResult> Chart(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var admission = await client.GetFromJsonAsync<IPDAdmission>($"IPD/admission/{id}");
        if (admission == null) return NotFound();

        ViewBag.Charts = await client.GetFromJsonAsync<List<IPDChart>>($"IPD/charts/{id}") ?? new();
        return View(admission);
    }

    // 5. Add Nursing Chart Entry (POST)
    [HttpPost]
    public async Task<IActionResult> AddChart(IPDChart chart)
    {
        var client = _httpClientFactory.CreateClient("API");
        await client.PostAsJsonAsync("IPD/chart", chart);
        return RedirectToAction(nameof(Chart), new { id = chart.IPDAdmissionId });
    }

    // 6. Discharge Patient (GET)
    [HttpGet]
    public async Task<IActionResult> Discharge(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var admission = await client.GetFromJsonAsync<IPDAdmission>($"IPD/admission/{id}");
        if (admission == null) return NotFound();
        return View(admission);
    }

    // 7. Discharge Patient (POST)
    [HttpPost]
    public async Task<IActionResult> Discharge(int id, string dischargeSummary)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync($"IPD/discharge/{id}", dischargeSummary);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        ModelState.AddModelError("", "Failed to process discharge.");
        var admission = await client.GetFromJsonAsync<IPDAdmission>($"IPD/admission/{id}");
        return View(admission);
    }

    private async Task LoadDropdownsAsync()
    {
        var client = _httpClientFactory.CreateClient("API");

        // Default empty lists initialize karein taake ViewBag kabi null na ho
        List<Patient> patients = new();
        List<Room> rooms = new();
        List<Doctor> doctors = new();

        try
        {
            var patResponse = await client.GetFromJsonAsync<List<Patient>>("Patient/get");
            if (patResponse != null) patients = patResponse;
        }
        catch { /* API call fail hone par empty list rahay gi */ }

        try
        {
            var roomResponse = await client.GetFromJsonAsync<List<Room>>("Rooms");
            if (roomResponse != null) rooms = roomResponse;
        }
        catch { }

        try
        {
            var docResponse = await client.GetFromJsonAsync<List<Doctor>>("Doctor/get");
            if (docResponse != null) doctors = docResponse;
        }
        catch { }

        //SelectList ko safely assign karein (Ensure properties like "Id" and "FullName" exist in your models)
        ViewBag.Patients = new SelectList(patients, "Id", "PName");
        ViewBag.Rooms = new SelectList(rooms.Where(r => r.IsAvailable), "Id", "RoomNumber");
        ViewBag.Doctors = new SelectList(doctors, "Id", "Name");
    }
}