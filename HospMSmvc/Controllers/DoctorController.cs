using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.DTO;
using HospMSmvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;


namespace HospMSmvc.Controllers;



public class DoctorController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;


    public DoctorController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize(Roles = "Doctor,Admin, Nurse, Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Doctor/get");
        var doctorlist = await response.Content.ReadFromJsonAsync<List<Doctor>>();

        await PopulateSpecializations();

        return View(doctorlist);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create(bool popup = false)
    {
        ViewBag.IsPopup = popup;

        await PopulateSpecializations();

        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(Doctor doct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var client = _httpClientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync("Doctor/create", doct);

        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("Failed to create doctor");
        }

        var createdDoctor = await response.Content.ReadFromJsonAsync<Doctor>();

        return RedirectToAction("Index", "Doctor");
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Doctor/details-full/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("Doctor not found");
        }

        var vm = await response.Content.ReadFromJsonAsync<DoctorDetailsVM>();



        await PopulateSpecializations();

        return View(vm);
    }

    //new
    [Authorize(Roles = "Doctor,Admin, Nurse, Receptionist")]
    [HttpGet]
    [Route("Doctor/GetBySpecialization/{specId}")]
    public async Task<IActionResult> GetBySpecialization(int specId)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Doctor/get-by-specialization/{specId}");

        if (!response.IsSuccessStatusCode)
            return Json(new List<DoctorNearestSlotVM>());

        var json = await response.Content.ReadAsStringAsync();

        var doctors = JsonSerializer.Deserialize<List<DoctorNearestSlotVM>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<DoctorNearestSlotVM>();

        return Json(doctors);
    }


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/details/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var doctor = await response.Content.ReadFromJsonAsync<Doctor>();
        await PopulateSpecializations();
        return View(doctor);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Doctor doctor)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSpecializations();
            return View(doctor);
        }

        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Doctor/update/{id}", doctor);

        if (!response.IsSuccessStatusCode)
            return BadRequest("Failed to update doctor.");

        return RedirectToAction("Index");
    }


    [Authorize(Roles = "Doctor,Admin")]
    // Doctor Dashboard
    [HttpGet]
    public async Task<IActionResult> Dashboard(/*int doctorId = 10*/)
    {

        // ✅ Session se DoctorId lo
        var staffId = HttpContext.Session.GetInt32("StaffId") ?? 0;
        var doctorId = HttpContext.Session.GetInt32("DoctorId") ?? 0;

        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/my-appointments/{doctorId}");
        var appointments = await response.Content.ReadFromJsonAsync<List<DoctorPatientVM>>() ?? new();

        return View(appointments);
    }


    [Authorize(Roles = "Doctor,Admin")]
    // Patient Detail + Vitals + Prescription form
    [HttpGet]
    public async Task<IActionResult> PatientDetail(int appointmentId, int doctorId /*= 2*/)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/patient-detail/{appointmentId}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var detail = System.Text.Json.JsonSerializer
            .Deserialize<PatientDetailVM>(json,
            new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        ViewBag.DoctorId = doctorId;
        return View(detail);
    }


    //new
    [Authorize(Roles = "Doctor,Admin")]
    [HttpPost]
    public async Task<IActionResult> SavePrescription([FromBody] SavePrescriptionRequest request)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("Doctor/save-prescription", request);

        if (!response.IsSuccessStatusCode)
            return BadRequest("Prescription save failed");

        var prescriptionId = await response.Content.ReadFromJsonAsync<int>();  
        return Ok(prescriptionId);  
    }


    //new
    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet]
    public async Task<IActionResult> PrintPrescription(int prescriptionId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/prescription-details/{prescriptionId}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var data = System.Text.Json.JsonSerializer.Deserialize<PrescriptionPrintVM>(
            json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(data);
    }

    //new
    [Authorize(Roles = "Doctor,Admin")]
    [HttpPost]
    public async Task<IActionResult> SaveDiagnosis([FromBody] SaveDiagnosisRequest request)
    {
        var client = _httpClientFactory.CreateClient("API");

        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("Doctor/save-diagnosis", request);

        if (!response.IsSuccessStatusCode)
            return BadRequest("Diagnosis save failed");

        var diagnosisId = await response.Content.ReadFromJsonAsync<int>();
        return Ok(diagnosisId);
    }


    //specializationList access methodh
    private async Task PopulateSpecializations()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Doctor/get-spe");
        var specializations = await response.Content.ReadFromJsonAsync<List<Specialization>>() ?? new List<Specialization>();

        ViewBag.Specializations = new SelectList(specializations, "Id", "Name");
    }

    
    //DoctorList access methodh

    private async Task PopulateDoctor()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Doctor/get");

        var doctor = await response.Content.ReadFromJsonAsync<List<Doctor>>();
        ViewBag.Doctors = doctor;
    }
}
