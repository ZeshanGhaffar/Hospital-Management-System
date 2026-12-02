using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Twilio.Http;

namespace HospMSmvc.Controllers;


[Authorize(Roles = "Receptionist,Admin")]
public class PatientController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PatientController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize(Roles = "Receptionist,Admin,Doctor,Nurse")]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
       
        var patients = await client.GetFromJsonAsync<List<Hospital.Shared.Models.Patient>>("patient/get") ?? new();
        return View(patients);
    }


    [HttpGet]
    public IActionResult Create(bool popup = false)
    {
        ViewBag.IsPopup = popup;
        return View();
    }


    //[HttpPost]
    //public async Task<IActionResult> Create(Patient patient)
    //{
    //    if (!ModelState.IsValid)
    //        return BadRequest(ModelState);

    //    var client = _httpClientFactory.CreateClient("API");
    //    var response = await client.PostAsJsonAsync("Patient/create", patient);

    //    if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
    //    {
    //        var conflict = await response.Content.ReadFromJsonAsync<ConflictResponse>();
    //        return Json(new
    //        {
    //            patient = conflict.patient,
    //            isExistingPatient = true,
    //            message = conflict.message
    //        });
    //    }

    //    if (!response.IsSuccessStatusCode)
    //        return BadRequest("Failed to create patient.");

    //    var created = await response.Content.ReadFromJsonAsync<Patient>();
    //    return Json(new
    //    {
    //        patient = created,
    //        isExistingPatient = false
    //    });
    //}

    [HttpPost]
    public async Task<IActionResult> Create(Patient patient)
    {
        if (!ModelState.IsValid)  //new
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .Select(x => new
                {
                    Field = x.Key,
                    Errors = x.Value!.Errors.Select(e => e.ErrorMessage)
                });

            return BadRequest(new
            {
                message = "Patient validation failed.",
                errors
            });
        }

        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Patient/create", patient);

        // Agar patient pehle se mojood hai (409 Conflict)
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            var errorData = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();

            var patientData = System.Text.Json.JsonSerializer.Deserialize<Patient>(errorData.GetProperty("patient").GetRawText());
            string msg = errorData.GetProperty("message").GetString();

            return Json(new
            {
                patient = patientData,
                isExistingPatient = true,
                message = msg
            });
        }

        if (!response.IsSuccessStatusCode)  //new
        {
            var apiError = await response.Content.ReadAsStringAsync();

            Console.WriteLine("PATIENT API ERROR");
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {apiError}");

            return StatusCode((int)response.StatusCode, new
            {
                message = "Patient API failed.",
                apiStatusCode = (int)response.StatusCode,
                apiResponse = apiError
            });
        }

        var created = await response.Content.ReadFromJsonAsync<Patient>();
        return Json(new
        {
            patient = created,
            isExistingPatient = false
        });
    }

    //[HttpGet]
    //public async Task<IActionResult> SearchPatient(string phone)
    //{
    //    if (string.IsNullOrWhiteSpace(phone))
    //        return View(new List<Patient>());

    //    var client = _httpClientFactory.CreateClient("API");

    //    var response = await client.GetAsync($"Patient/search?phone={phone}");

    //    if (!response.IsSuccessStatusCode)
    //        return View(new List<Patient>());

    //    var data = await response.Content.ReadFromJsonAsync<List<Patient>>();

    //    return PartialView(data);
    //}


    //new

    [HttpGet]
    public async Task<IActionResult> SearchPatient(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return PartialView(
                "SearchPatient",
                new List<Patient>()
            );
        }

        phone = phone.Trim();

        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync(
            $"Patient/search?phone={Uri.EscapeDataString(phone)}"
        );

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            Console.WriteLine("PATIENT SEARCH ERROR");
            Console.WriteLine(response.StatusCode);
            Console.WriteLine(error);

            return PartialView(
                "SearchPatient",
                new List<Patient>()
            );
        }

        var data = await response.Content
            .ReadFromJsonAsync<List<Patient>>();

        return PartialView(
            "SearchPatient",
            data ?? new List<Patient>()
        );
    }

    [HttpGet]
    public async Task<IActionResult> GetPhones(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return Json(new List<string>());

        Console.WriteLine($"Search term: {term}");


        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Patient/phones?term={term}");

        if (!response.IsSuccessStatusCode)
            return Json(new List<string>());

        var phones = await response.Content.ReadFromJsonAsync<List<string>>();

        return Json(phones);
    }

    //new

    [HttpGet]
    public async Task<IActionResult> GetPatientsByPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return Json(new List<Patient>());

        phone = phone.Trim();

        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync(
            $"Patient/search?phone={Uri.EscapeDataString(phone)}"
        );

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            Console.WriteLine("GET PATIENTS BY PHONE ERROR");
            Console.WriteLine(response.StatusCode);
            Console.WriteLine(error);

            return StatusCode((int)response.StatusCode);
        }

        var patients = await response.Content
            .ReadFromJsonAsync<List<Patient>>();

        return Json(patients ?? new List<Patient>());
    }

    //new

    [HttpGet]
    public async Task<IActionResult> GetDoctorsBySpecialization(int specId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/get-by-specialization/{specId}");

        if (!response.IsSuccessStatusCode)
            return Json(new List<Doctor>());

        var doctors = await response.Content.ReadFromJsonAsync<List<Doctor>>() ?? new List<Doctor>();
        return Json(doctors);
    }

    [HttpGet]
    public async Task<IActionResult> MedicalHistory(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Patient/medical-history/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return View(new List<PatientHistoryVM>());
        }

        var history = await response.Content.ReadFromJsonAsync<List<PatientHistoryVM>>() ?? new();
        ViewBag.PatientId = id;
        return View(history);
    }

    [HttpGet]
    public IActionResult Portal(int id)
    {
        return RedirectToAction("Dashboard", "PatientPortal", new { patientId = id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Patient/details/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var patient = await response.Content.ReadFromJsonAsync<Patient>();
        return View(patient);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Patient patient)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PutAsJsonAsync($"Patient/update/{patient.Id}", patient);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to update patient details.");
            return View(patient);
        }

        TempData["Success"] = "Patient updated successfully!";
        return RedirectToAction(nameof(Index));
    }


}
