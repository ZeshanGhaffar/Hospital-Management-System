using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Department;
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

        await PopulateSpecializations();

        var response = await client.GetAsync("Doctor/get");

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"API Call Failed ({response.StatusCode}): {errorContent}";
            return View(new List<Doctor>());
        }

        var rawJson = await response.Content.ReadAsStringAsync();

        // Fix: ReferenceHandler Added for Many-to-Many relationships
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };

        var doctorlist = JsonSerializer.Deserialize<List<Doctor>>(rawJson, options) ?? new List<Doctor>();

        return View(doctorlist);
    }


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create(bool popup = false)
    {
        var client = _httpClientFactory.CreateClient("API");

        ViewBag.IsPopup = popup;

        var deptResponse = await client.GetAsync("Department/get");
        var departments = await deptResponse.Content.ReadFromJsonAsync<List<DepartmentListVM>>() ?? new();

        ViewBag.Departments = departments;

        var staffResponse = await client.GetAsync("Staff/doctor-staff");

        if (staffResponse.IsSuccessStatusCode)
        {
            var doctorStaff = await staffResponse.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();

            ViewBag.DoctorStaff = doctorStaff;
        }
        else
        {
            ViewBag.DoctorStaff = new List<StaffMember>();
        }

        await PopulateSpecializations();

        return View(new DoctorCreateEditVM());
    }



    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(DoctorCreateEditVM vm)
    {
        var client = _httpClientFactory.CreateClient("API");
        ModelState.Remove(nameof(vm.SpecializationId));

        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(client);
            return View(vm);
        }

        var response = await client.PostAsJsonAsync("Doctor/create", vm);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);
            await PopulateDropdowns(client);
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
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
        {
            return Json(new List<DoctorNearestSlotVM>());
        }
          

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

        var response = await client.GetAsync($"Doctor/get-for-edit/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var vm = await response.Content.ReadFromJsonAsync<DoctorCreateEditVM>();
        if (vm == null) return NotFound();

        ViewBag.StaffName = vm.StaffName;

        await PopulateDropdowns(client, isEdit: true);

        return View(vm);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, DoctorCreateEditVM vm)
    {
        var client = _httpClientFactory.CreateClient("API");

        ModelState.Remove("SpecializationId");
        ModelState.Remove("StaffName");

        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(client, isEdit: true);
            return View(vm);
        }

        var response = await client.PutAsJsonAsync($"Doctor/update/{id}", vm);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);

            await PopulateDropdowns(client, isEdit: true);
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.DeleteAsync($"Doctor/delete/{id}");

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Failed to delete doctor.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Doctor deleted successfully.";
        return RedirectToAction(nameof(Index));
    }


    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var doctorId = HttpContext.Session.GetInt32("DoctorId") ?? 0;
        var staffId = HttpContext.Session.GetInt32("StaffId") ?? 0;

        var client = _httpClientFactory.CreateClient("API");

        // Clean API Call with both DoctorId & StaffId as query parameters
        var response = await client.GetAsync($"Doctor/my-appointments?doctorId={doctorId}&staffId={staffId}");

        var appointments = new List<DoctorPatientVM>();
        if (response.IsSuccessStatusCode)
        {
            appointments = await response.Content.ReadFromJsonAsync<List<DoctorPatientVM>>() ?? new();
        }

        return View(appointments);
    }


    [Authorize(Roles = "Doctor,Admin")]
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
    [HttpGet]
    public async Task<IActionResult> Prescriptions()
    {
        var doctorId = HttpContext.Session.GetInt32("DoctorId") ?? 0;
        var client = _httpClientFactory.CreateClient("API");

        // API ko call karein jo humne abhi banai hai
        var response = await client.GetAsync($"Doctor/all-prescriptions?doctorId={doctorId}");

        if (!response.IsSuccessStatusCode)
        {
            return View(new List<PrescriptionPrintVM>());
        }

        var prescriptions = await response.Content.ReadFromJsonAsync<List<PrescriptionPrintVM>>() ?? new();
        return View(prescriptions);
    }

    [Authorize(Roles = "Doctor,Admin")]
    [HttpPost]
    public async Task<IActionResult> SavePrescription([FromBody] SavePrescriptionRequest request)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        // API Post Call
        var response = await client.PostAsJsonAsync("Doctor/save-prescription", request);

        if (!response.IsSuccessStatusCode)
        {
            var errContent = await response.Content.ReadAsStringAsync();
            return Json(new { success = false, message = "Prescription save failed on server." });
        }

        // 🟢 Directly read as int (ApiResponse wrapper ki zaroorat nahi)
        var prescriptionId = await response.Content.ReadFromJsonAsync<int>();

        string msg = request.IsFinalSign
            ? "Prescription Signed & Consultation Completed!"
            : "Prescription Draft Saved Successfully!";

        return Json(new
        {
            success = true,
            prescriptionId = prescriptionId,
            message = msg
        });
    }

    //new
    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet("Doctor/PrintPrescription/{prescriptionId}")]
    public async Task<IActionResult> PrintPrescription(int prescriptionId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Doctor/prescription-details/{prescriptionId}");
        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }
        var json = await response.Content.ReadAsStringAsync();
        var data = System.Text.Json.JsonSerializer.Deserialize<PrescriptionPrintVM>(
            json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View("PrintPrescription", data);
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



    [Authorize(Roles = "Doctor,Admin,Nurse")]
    [HttpGet]
    public async Task<IActionResult> GetPatientHistory(int patientId)
    {
        if (patientId <= 0)
        {
            return BadRequest("Invalid Patient ID.");
        }

        var client = _httpClientFactory.CreateClient("API");

        // Call Patient API Endpoint
        var response = await client.GetAsync($"patient/medical-history/{patientId}");

        if (!response.IsSuccessStatusCode)
        {
            return PartialView("_PatientHistoryPartial", new List<PatientHistoryVM>());
        }

        var historyList = await response.Content.ReadFromJsonAsync<List<PatientHistoryVM>>() ?? new();

        // Doctor Consultation View ke Modal ke liye Partial View return kare ga
        return PartialView("_PatientHistoryPartial", historyList);
    }



    [HttpGet]
    public IActionResult Consultation(int patientId, int doctorId, int? appointmentId)
    {
        ViewBag.PatientId = patientId;
        ViewBag.DoctorId = doctorId;
        ViewBag.AppointmentId = appointmentId;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SaveConsultation([FromBody] PrescriptionDTO dto)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("PrescriptionApi/Create", dto);

        if (response.IsSuccessStatusCode)
        {
            return Json(new { success = true, redirectUrl = Url.Action("Index", "Billing") });
        }

        return Json(new { success = false, message = "Failed to save prescription." });
    }

    // Helper: Safe Population of Specializations Dropdown
    private async Task PopulateSpecializations()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("API");
            var response = await client.GetAsync("Doctor/get-spe");

            if (response.IsSuccessStatusCode)
            {
                var specializations = await response.Content.ReadFromJsonAsync<List<Specialization>>() ?? new List<Specialization>();

                ViewBag.Specializations = specializations.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                }).ToList();
            }
            else
            {
                ViewBag.Specializations = new List<SelectListItem>();
            }
        }
        catch
        {
            // Fallback empty list on connection/parsing errors to avoid NULL exception in View
            ViewBag.Specializations = new List<SelectListItem>();
        }
    }


    //DoctorList access methodh

    private async Task PopulateDoctor()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Doctor/get");

        var doctor = await response.Content.ReadFromJsonAsync<List<Doctor>>();
        ViewBag.Doctors = doctor;
    }


    private async Task PopulateDropdowns(HttpClient client, bool isEdit = false)
    {
        await PopulateSpecializations();

        var deptResponse = await client.GetAsync("Department/get");
        if (deptResponse.IsSuccessStatusCode)
        {
            ViewBag.Departments = await deptResponse.Content.ReadFromJsonAsync<List<DepartmentListVM>>() ?? new();
        }

        if (!isEdit)
        {
            var staffResponse = await client.GetAsync("Staff/doctor-staff");
            if (staffResponse.IsSuccessStatusCode)
            {
                ViewBag.DoctorStaff = await staffResponse.Content.ReadFromJsonAsync<List<StaffMember>>() ?? new();
            }
        }
    }
}
