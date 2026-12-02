using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Emergency;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

public class EmergencyController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EmergencyController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("EmergencyApi/cases");

        if (!response.IsSuccessStatusCode)
        {
            return View("~/Views/Emergenc1/Index.cshtml", new List<EmergencyTriageVM>());
        }

        var list = await response.Content.ReadFromJsonAsync<List<EmergencyTriageVM>>() ?? new();
        return View("~/Views/Emergenc1/Index.cshtml", list);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> TriageIntake()
    {
        var client = _httpClientFactory.CreateClient("API");
        var viewModel = await PopulateDropdownsAsync(client, new EmergencyTriageVM());
        return View("~/Views/Emergenc1/TriageIntake.cshtml", viewModel);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TriageIntake(EmergencyTriageVM model)
    {
        var client = _httpClientFactory.CreateClient("API");

        if (!ModelState.IsValid)
        {
            var invalidVm = await PopulateDropdownsAsync(client, model);
            return View("~/Views/Emergenc1/TriageIntake.cshtml", invalidVm);
        }

        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("EmergencyApi/triage-intake", model);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to submit ER Triage.");
            var failedVm = await PopulateDropdownsAsync(client, model);
            return View("~/Views/Emergenc1/TriageIntake.cshtml", failedVm);
        }

        TempData["Success"] = "Patient successfully added to ER Trauma Queue!";
        return RedirectToAction(nameof(Index));
    }

    private async Task<EmergencyTriageVM> PopulateDropdownsAsync(HttpClient client, EmergencyTriageVM vm)
    {
        var patResp = await client.GetAsync("Patient/get");
        if (patResp.IsSuccessStatusCode)
        {
            var patients = await patResp.Content.ReadFromJsonAsync<List<Patient>>() ?? new();
            vm.PatientsList = patients.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.PName} (MRN: {p.MRN})"
            });
        }

        var docResp = await client.GetAsync("Doctor/get");
        if (docResp.IsSuccessStatusCode)
        {
            var doctors = await docResp.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();
            vm.DoctorsList = doctors.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"Dr. {d.Name}"
            });
        }

        return vm;
    }
}











