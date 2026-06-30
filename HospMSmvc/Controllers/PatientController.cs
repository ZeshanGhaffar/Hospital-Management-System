using Hospital.Shared.Models;
using HospMSmvc.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HospMSmvc.Controllers;


[Authorize(Roles = "Receptionist,Admin")]
public class PatientController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PatientController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Create(bool popup = false)
    {
        ViewBag.IsPopup = popup;
        return View();
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(Patient patient)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Patient/create", patient);

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            var conflict = await response.Content.ReadFromJsonAsync<ConflictResponse>();
            return Json(new
            {
                patient = conflict.patient,
                isExistingPatient = true,
                message = conflict.message
            });
        }

        if (!response.IsSuccessStatusCode)
            return BadRequest("Failed to create patient.");

        var created = await response.Content.ReadFromJsonAsync<Patient>();
        return Json(new
        {
            patient = created,
            isExistingPatient = false
        });
    }


    [HttpGet]
    public async Task<IActionResult> SearchPatient(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return View(new List<Patient>());

        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Patient/search?phone={phone}");

        if (!response.IsSuccessStatusCode)
            return View(new List<Patient>());

        var data = await response.Content.ReadFromJsonAsync<List<Patient>>();

        return PartialView(data);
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
    public async Task<IActionResult> GetDoctorsBySpecialization(int specId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/get-by-specialization/{specId}");

        if (!response.IsSuccessStatusCode)
            return Json(new List<Doctor>());

        var doctors = await response.Content.ReadFromJsonAsync<List<Doctor>>() ?? new List<Doctor>();
        return Json(doctors);
    }
}
