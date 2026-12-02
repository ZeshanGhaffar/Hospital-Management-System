using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using HospMSmvc.DTO;
using HospMSmvc.Services.Interfaces;
using HospMSmvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace HospMSmvc.Controllers;

public class AppointmentController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IAppointmentClientService _appointmentService;

    public AppointmentController(IHttpClientFactory httpClientFactory, IAppointmentClientService appointmentService)
    {
        _httpClientFactory = httpClientFactory;
        _appointmentService = appointmentService;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var appointments = await _appointmentService.GetAllAsync();
        return View(appointments);
    }

    
    //new
    [HttpGet]
    public async Task<IActionResult> Create(int doctorId = 0, int patientId = 0, int scheduleDetailId = 0)
    {
        // Agar sidebar se direct click kiya gaya hai aur IDs nahi hain
        if (doctorId == 0 || patientId == 0)
        {
            var emptyVm = new AppointmentVM
            {
                PatientName = "Please select a patient from Directory",
                DoctorName = "Please select a doctor",
                AvailableSlots = new List<AvailableSlotVM>()
            };
            ViewBag.Message = "Please select a patient and doctor first to issue a token.";
            return View(emptyVm);
        }

        try
        {
            var vm = await _appointmentService.BuildCreateVMAsync(doctorId, patientId, scheduleDetailId);
            return View(vm);
        }
        catch
        {
            return RedirectToAction("Index", "Patient");
        }
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost]
    public async Task<IActionResult> Create(AppointmentVM appointment)
    {



        if (!ModelState.IsValid)
            return BadRequest(ModelState);



        var request = await _appointmentService.BuildRequestAsync(appointment);
        var result = await _appointmentService.CreateAsync(request);

        if (result == null)
            return Content("Appointment create failed");

        if (string.IsNullOrEmpty(result.AppointmentTime))
            result.AppointmentTime = "Slot Not Generated";

        return View("AppointmentPreview", result);
    }


    [Authorize(Roles = "Admin,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        if (appointment == null)
            return NotFound();
        return View(appointment);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        if (appointment == null)
            return NotFound();

        return View(appointment);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, string status)
    {
        var success = await _appointmentService.UpdateStatusAsync(id, status);
        if (!success) return BadRequest("Status update failed");
        return RedirectToAction("Index");
    }


    [Authorize(Roles = "Receptionist, Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _appointmentService.DeleteAsync(id);
        if (!success) return BadRequest("Delete failed");
        return RedirectToAction("Index");
    }
}
