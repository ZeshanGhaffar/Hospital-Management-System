using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static JwtAuth.Services.Implementations.PatientService;

namespace JwtAuth.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly HospitalManagementSContext _context;
        private readonly IPatientService _patientService;

        public PatientController(HospitalManagementSContext context, IPatientService patientService)
        {
            _context = context;
            _patientService = patientService;
        }

    [Authorize(Roles = "Nurse,Admin, Doctor, Receptionist")]
    [HttpGet("get")]
        public async Task<IActionResult> GetPatient()
        {
            var patients = await _context.patient.ToListAsync();
            return Ok(patients);
        }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost("create")]
    public async Task<IActionResult> Create(Patient pat)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var patient = await _patientService.CreatePatientAsync(pat);
            return Ok(patient); // ← directly patient, no wrapper
        }
        catch (PatientAlreadyExistsException ex)
        {
            return Conflict(new
            {
                message = ex.Message,
                patient = ex.ExistingPatient,
                isExistingPatient = true
            });
        }
    }


    [HttpGet("search")]
        public async Task<IActionResult> Search(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return Ok(new List<Patient>());

            var patients = await _context.patient.Where(p => p.PhoneNo.Contains(phone)).ToListAsync();

            return Ok(patients);
        }



        [HttpGet("phones")]
        public async Task<IActionResult> GetPhones(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
        { 
                return Ok(new List<string>());
        }
        var phones = await _context.patient.Where(p => EF.Functions.Like(p.PhoneNo, "%" + term + "%"))
                
                .Select(p => p.PhoneNo.Trim())
                .Distinct()
                .Take(10)
                .ToListAsync();

            return Ok(phones);
        }


    [Authorize(Roles = "Nurse,Admin, Doctor, Receptionist")]
    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetPatient(int id)
    {
        var patient = await _context.patient.FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null)
            return NotFound();

        return Ok(patient);
    }
}