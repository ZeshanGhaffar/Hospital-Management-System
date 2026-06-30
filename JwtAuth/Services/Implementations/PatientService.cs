using Hospital.Shared.Models;
using JwtAuth.Data;
//using JwtAuth.Dtos;
using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class PatientService : IPatientService
{
    private readonly HospitalManagementSContext _context;

    public PatientService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<Patient> CreatePatientAsync(Patient dto)
    {
        // ================================
        // NORMALIZE INPUT
        // ================================

        string name = dto.PName?.Trim().ToLower() ?? "";
        string phone = dto.PhoneNo?.Trim() ?? "";

        // ================================
        // DUPLICATE CHECK (MOVE FROM CONTROLLER)
        // ================================

        var existingPatient = await _context.patient.FirstOrDefaultAsync(p => p.PhoneNo.Trim() == phone && p.PName.ToLower().Trim() == name);

        if (existingPatient != null)
        {
            throw new PatientAlreadyExistsException(existingPatient);
        }

        // ================================
        // CREATE NEW PATIENT
        // ================================

        var patient = new Patient
        {
            PName = dto.PName,
            CNIC = dto.CNIC,
            Gender = dto.Gender,
            PhoneNo = dto.PhoneNo,
            Address = dto.Address,
            Age = dto.Age,

            MRN = await GenerateMRN(),
            CreatedAt = DateTime.Now,
            LastVisit = DateTime.Now,
            IsActive = true
        };

        _context.patient.Add(patient);
        await _context.SaveChangesAsync();

        return patient;
    }

    public class PatientAlreadyExistsException : Exception
    {
        public Patient ExistingPatient { get; }
        public PatientAlreadyExistsException(Patient patient)
            : base("Patient already exists")
        {
            ExistingPatient = patient;
        }
    }

    // =========================================
    // GENERATE MRN
    // =========================================
    private async Task<string> GenerateMRN()
    {
        var lastPatient = await _context.patient
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (lastPatient != null && !string.IsNullOrEmpty(lastPatient.MRN))
        {
            string lastMrn = lastPatient.MRN.Replace("MRN-", "");
            if (int.TryParse(lastMrn, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return "MRN-" + nextNumber.ToString("D6");
    }
}