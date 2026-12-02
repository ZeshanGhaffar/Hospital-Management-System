using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using Hospital.Shared.ViewModels.Patient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace HospMSmvc.Controllers;

[Authorize(Roles = "Patient,Admin")]
public class PatientPortalController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PatientPortalController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }


    [HttpGet]
    public async Task<IActionResult> Dashboard(int? patientId)
    {
        int resolvedPatientId = GetCurrentPatientId(patientId);
        var client = _httpClientFactory.CreateClient("API");

        // 1. Dashboard Data fetch via API
        var response = await client.GetAsync($"Patient/dashboard/{resolvedPatientId}");
        PatientPortalDashboardVM dashboardData = new();
        if (response.IsSuccessStatusCode)
        {
            dashboardData = await response.Content.ReadFromJsonAsync<PatientPortalDashboardVM>() ?? new();
        }

        // 2. Agar Admin hai toh API ke zariye saare patients ki list le aayein
        if (User.IsInRole("Admin"))
        {
            var patientListResponse = await client.GetAsync("Patient/get");
            if (patientListResponse.IsSuccessStatusCode)
            {
                ViewBag.Patients = await patientListResponse.Content.ReadFromJsonAsync<List<Hospital.Shared.Models.Patient>>() ?? new();
            }
            else
            {
                ViewBag.Patients = new List<Hospital.Shared.Models.Patient>();
            }
        }

        return View(dashboardData);
    }


    [HttpGet]
    public async Task<IActionResult> MyPrescriptions(int? patientId)
    {
        int resolvedPatientId = GetCurrentPatientId(patientId);
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Patient/prescriptions/{resolvedPatientId}");
        if (!response.IsSuccessStatusCode)
        {
            return View(new List<PrescriptionPrintVM>());
        }

        var prescriptions = await response.Content.ReadFromJsonAsync<List<PrescriptionPrintVM>>() ?? new();
        return View(prescriptions);
    }

    [HttpGet]
    public async Task<IActionResult> MyLabReports(int? patientId)
    {
        int resolvedPatientId = GetCurrentPatientId(patientId);
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Patient/lab-reports/{resolvedPatientId}");
        if (!response.IsSuccessStatusCode)
        {
            return View(new List<LabOrder>());
        }

        var reports = await response.Content.ReadFromJsonAsync<List<LabOrder>>() ?? new();
        return View(reports);
    }

    [HttpGet]
    public async Task<IActionResult> MyInvoices(int? patientId)
    {
        int resolvedPatientId = GetCurrentPatientId(patientId);
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Patient/invoices/{resolvedPatientId}");
        if (!response.IsSuccessStatusCode)
        {
            return View(new List<ChargeCapture>());
        }

        var invoices = await response.Content.ReadFromJsonAsync<List<ChargeCapture>>() ?? new();
        return View(invoices);
    }

    
    private int GetCurrentPatientId(int? queryPatientId = null)
    {
        if (User.IsInRole("Admin") && queryPatientId.HasValue && queryPatientId.Value > 0)
        {
            return queryPatientId.Value;
        }

        int? sessionPatientId = HttpContext.Session.GetInt32("PatientId");
        if (sessionPatientId.HasValue)
        {
            return sessionPatientId.Value;
        }

        return 1;
    }
}