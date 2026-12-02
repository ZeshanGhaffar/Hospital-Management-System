using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Op_Th___Surgical_Management;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

public class OTController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OTController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("OTApi/surgeries");

        if (!response.IsSuccessStatusCode)
        {
            return View(new List<SurgeryBookingVM>());
        }

        var list = await response.Content.ReadFromJsonAsync<List<SurgeryBookingVM>>() ?? new();
        return View(list);
    }

    [Authorize(Roles = "Admin,Doctor")]
    [HttpGet]
    public async Task<IActionResult> BookSurgery(int? patientId, int? doctorId)
    {
        var client = _httpClientFactory.CreateClient("API");

        var viewModel = new SurgeryBookingVM
        {
            ScheduledDate = DateTime.Now,
            PatientId = patientId ?? 0,
            DoctorId = doctorId ?? 0
        };

        // 1. Fetch Patients for Dropdown (Using PatientController API: /api/Patient/get)
        var patResponse = await client.GetAsync("Patient/get");
        if (patResponse.IsSuccessStatusCode)
        {
            var patients = await patResponse.Content.ReadFromJsonAsync<List<Patient>>() ?? new();
            viewModel.PatientsList = patients.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.PName} (MRN: {p.MRN})"
            });
        }

        // 2. Fetch Doctors for Dropdown (Using DoctorController API: /api/Doctor/get)
        var docResponse = await client.GetAsync("Doctor/get");
        if (docResponse.IsSuccessStatusCode)
        {
            var doctors = await docResponse.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();
            viewModel.DoctorsList = doctors.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"Dr. {d.Name}"
            });
        }

        
        // 3. Fetch Rooms / OTs for Dropdown (Using RoomsController API: /api/Rooms)
        var roomResponse = await client.GetAsync("Rooms");
        if (roomResponse.IsSuccessStatusCode)
        {
            var rooms = await roomResponse.Content.ReadFromJsonAsync<List<Room>>() ?? new();
            viewModel.RoomsList = rooms.Select(r => new SelectListItem
            {
                Value = r.RoomNumber, // Dropdown ki selected value mein Room Number jayega
                Text = $"{r.RoomNumber} ({r.RoomType})" // Display text mein Room Number aur Type dono show honge (e.g. OT-1 (Operation Theatre))
            });
        }
        else
        {
            // Fallback hardcoded list agar API fail ho jaye
            viewModel.RoomsList = new List<SelectListItem>
            {
                new SelectListItem { Value = "OT-1", Text = "OT-1 (General Operation Theatre)" },
                new SelectListItem { Value = "OT-2", Text = "OT-2 (Cardio Operation Theatre)" },
                new SelectListItem { Value = "OT-3", Text = "OT-3 (Ortho Operation Theatre)" }
            };
        }

        return View(viewModel);
    }

    [Authorize(Roles = "Admin,Doctor")]
    [HttpPost]
    public async Task<IActionResult> BookSurgery(SurgeryBookingVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("OTApi/book-surgery", model);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to book surgery.");

            // Re-populate dropdowns if validation fails and view re-returns
            return await BookSurgery(model.PatientId, model.DoctorId);
        }

        TempData["Success"] = "Surgery scheduled successfully!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpGet]
    public async Task<IActionResult> TheatreLog(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"OTApi/surgery/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var vm = await response.Content.ReadFromJsonAsync<SurgeryBookingVM>();
        return View(vm);
    }

    [Authorize(Roles = "Admin,Doctor")]
    [HttpPost]
    public async Task<IActionResult> SaveTheatreLog(TheatreLogUpdateVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("OTApi/save-theatre-log", model);
        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Failed to save theatre log.";
            return RedirectToAction(nameof(TheatreLog), new { id = model.SurgeryBookingId });
        }

        TempData["Success"] = "Theatre log completed successfully!";
        return RedirectToAction(nameof(Index));
    }
}