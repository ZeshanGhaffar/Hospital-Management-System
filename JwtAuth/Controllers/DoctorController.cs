using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using Hospital.Shared.ViewModels.Doctor;
using JwtAuth.Data;
using JwtAuth.Services.Implementations;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DoctorController : ControllerBase
{
    private readonly HospitalManagementSContext _context;
    private readonly IDoctorService _dservice;
    private readonly IScheduleService _scheduleService;

    public DoctorController(HospitalManagementSContext context, IDoctorService dservice, IScheduleService scheduleService)
    {
        _context = context;
        _dservice = dservice;
        _scheduleService = scheduleService;
    }


    [HttpGet("get-spe")]
    public async Task<IActionResult> GetSpecializations()
    {
        var specs = await _context.specialization.ToListAsync();
        return Ok(specs);
    }


    [Authorize(Roles = "Admin,Receptionist, Nurse, Doctor")]
    [HttpGet("get")]
    public async Task<IActionResult> GetDoctor()
    {
        var doctor = await _context.doctor.Include(d => d.Specialization).ToListAsync();
        return Ok(doctor);
    }

    //new

    [HttpGet("get-by-specialization/{specializationId}")]
    public async Task<IActionResult> GetDoctors(int specializationId)
    {
        var data = await _dservice.GetDoctorsBySpecialization(specializationId);
        return Ok(data);
    }


    //old
    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetDoctorById(int id)
    {
        var doctor = await _context.doctor.Include(d => d.Specialization).FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null)
            return NotFound();

        return Ok(doctor);
    }

    //new
    [Authorize(Roles = "Admin")]
    [HttpGet("details-full/{id}")]
    public async Task<IActionResult> GetDoctorDetailsFull(int id)
    {
        var vm = await _dservice.GetDoctorDetailsFullAsync(id);

        if (vm == null)
            return NotFound();

        return Ok(vm);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost("create")]
    public async Task<IActionResult> CreateDoctor(Doctor doct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var doctor = await _dservice.CreateDoctorAsync(doct);
        return Ok(doctor);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("update/{id}")]
    public async Task<IActionResult> UpdateDoctor(int id, Doctor doct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _dservice.UpdateDoctorAsync(id, doct);
        if (updated == null)
            return NotFound();

        return Ok(updated);
    }


    //new
    [HttpGet("available-slots/{doctorId}/{scheduleDetailId}")]
    public async Task<IActionResult> GetAvailableSlots(int doctorId, int scheduleDetailId)
    {
        var slots = await _dservice.GetAvailableSlotsAsync(doctorId, scheduleDetailId);

        return Ok(slots);
    }

    // ✅ Doctor current appointments
    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet("my-appointments/{doctorId}")]
    public async Task<IActionResult> GetMyAppointments(int doctorId)
    {
        var result = await _dservice.GetMyAppointmentsAsync(doctorId);
        return Ok(result);
    }

    // ✅ Patient detail + Vitals
    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet("patient-detail/{appointmentId}")]
    public async Task<IActionResult> GetPatientDetail(int appointmentId)
    {
        var result = await _dservice.GetPatientDetailAsync(appointmentId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    // ✅ Prescription save
    [Authorize(Roles = "Doctor,Admin")]
    [HttpPost("save-prescription")]
    public async Task<IActionResult> SavePrescription([FromBody] SavePrescriptionRequest request)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        var userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var id = await _dservice.SavePrescriptionAsync(request, userId);
        return Ok(id);
    }

    //new

    [HttpGet("prescription-details/{prescriptionId}")]
    public async Task<IActionResult> GetPrescriptionDetails(int prescriptionId)
    {
        var result =
            await _dservice.GetPrescriptionDetailsAsync(prescriptionId);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    //new

    [HttpGet("diagnosis/{appointmentId}")]
    public async Task<IActionResult> GetDiagnosis(int appointmentId)
    {
        var diagnosis = await _dservice.GetDiagnosisAsync(appointmentId);
        return Ok(diagnosis);
    }

    [Authorize(Roles = "Doctor,Admin")]
    [HttpPost("save-diagnosis")]
    public async Task<IActionResult> SaveDiagnosis([FromBody] SaveDiagnosisRequest request)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        var userId = string.IsNullOrEmpty(userIdHeader) ? 0 : int.Parse(userIdHeader);

        var id = await _dservice.SaveDiagnosisAsync(request, userId);
        return Ok(id);
    }
}
