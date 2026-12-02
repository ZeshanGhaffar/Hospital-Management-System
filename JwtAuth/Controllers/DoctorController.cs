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


    //[Authorize(Roles = "Admin,Receptionist, Nurse, Doctor")]
    //[HttpGet("get")]
    //public async Task<IActionResult> GetDoctor()
    //{
    //    try
    //    {
    //        var doctor = await _context.doctor.Include(d => d.Specialization).Include(d => d.Department).Include(d => d.StaffMember).ThenInclude(s => s.Department).Where(d => d.StaffId != null).ToListAsync();
    //        return Ok(doctor);
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(ex.ToString());
    //    }
    //}

    [Authorize(Roles = "Admin,Receptionist, Nurse, Doctor")]
    [HttpGet("get")]
    public async Task<IActionResult> GetDoctor()
    {
        try
        {
            var doctors = await _context.doctor
                .AsNoTracking()
                .Include(d => d.Department)
                .Include(d => d.DoctorSpecializations)
                    .ThenInclude(ds => ds.Specialization)
                .Where(d => d.IsDeleted == false || d.IsDeleted == null)
                .ToListAsync();

            return Ok(doctors);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"API Error: {ex.Message}");
        }
    }



    //new

    [HttpGet("get-by-specialization/{specializationId}")]
    public async Task<IActionResult> GetDoctors(int specializationId)
    {
        var data = await _dservice.GetDoctorsBySpecialization(specializationId);
        return Ok(data);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetDoctorById(int id)
    {
        var doctor = await _context.doctor.Include(d => d.DoctorSpecializations).ThenInclude(ds => ds.Specialization).Include(d => d.Department).Include(d => d.StaffMember).FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null)
        {
            return NotFound();
        }
        return Ok(doctor);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("details-full/{id}")]
    public async Task<IActionResult> GetDoctorDetailsFull(int id)
    {
        var vm = await _dservice.GetDoctorDetailsFullAsync(id);

        if (vm == null)
        {
            return NotFound();
        }
        return Ok(vm);
    }

    [HttpGet("get-for-edit/{id}")]
    public async Task<IActionResult> GetForEdit(int id)
    {
        var vm = await _dservice.GetForEditAsync(id);
        if (vm == null)
            return NotFound(new { message = "Doctor not found." });

        return Ok(vm);
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] DoctorCreateEditVM vm)
    {
        try
        {
            var doctorId = await _dservice.CreateDoctorAsync(vm);
            return Ok(new { success = true, id = doctorId, message = "Doctor created successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> UpdateDoctor(int id, [FromBody] DoctorCreateEditVM vm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var doctor = await _dservice.UpdateDoctorAsync(id, vm);
            if (doctor == null)
                return NotFound(new { message = "Doctor not found." });

            return Ok(doctor);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> SoftDeleteDoctor(int id)
    {
        var userIdHeader = Request.Headers["UserId"].FirstOrDefault();
        int? userId = string.IsNullOrEmpty(userIdHeader) ? null : int.Parse(userIdHeader);

        var isDeleted = await _dservice.SoftDeleteDoctorAsync(id, userId);

        if (!isDeleted)
        {
            return NotFound(new { success = false, message = "Doctor not found or already deleted." });
        }

        return Ok(new { success = true, message = "Doctor deleted successfully." });
    }

    [HttpGet("available-slots/{doctorId}/{scheduleDetailId}")]
    public async Task<IActionResult> GetAvailableSlots(int doctorId, int scheduleDetailId)
    {
        var slots = await _dservice.GetAvailableSlotsAsync(doctorId, scheduleDetailId);

        return Ok(slots);
    }

    //[HttpGet("available-slots/{doctorId}")]
    //public async Task<IActionResult> GetAvailableSlots(int doctorId, [FromQuery] DateTime? date)
    //{
    //    DateTime targetDate = date ?? DateTime.Today;
    //    var slots = await _dservice.GetAvailableSlotsAsync(doctorId, targetDate);
    //    return Ok(slots);
    //}

    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet("my-appointments")]
    public async Task<IActionResult> GetMyAppointments([FromQuery] int doctorId, [FromQuery] int staffId)
    {
        var result = await _dservice.GetMyAppointmentsAsync(doctorId, staffId);
        return Ok(result);
    }

    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet("patient-detail/{appointmentId}")]
    public async Task<IActionResult> GetPatientDetail(int appointmentId)
    {
        var result = await _dservice.GetPatientDetailAsync(appointmentId);
        if (result == null) return NotFound();
        return Ok(result);
    }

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

    [Authorize(Roles = "Doctor,Admin")]
    [HttpGet("all-prescriptions")]
    public async Task<IActionResult> GetAllPrescriptions([FromQuery] int doctorId)
    {
        var result = await _dservice.GetAllPrescriptionsAsync(doctorId);
        return Ok(result);
    }


    [HttpGet("prescription-details/{prescriptionId}")]
    public async Task<IActionResult> GetPrescriptionDetails(int prescriptionId)
    {
        var result = await _dservice.GetPrescriptionDetailsAsync(prescriptionId);


        if (result == null)
        {
            return NotFound();
        }
           

        return Ok(result);
    }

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
