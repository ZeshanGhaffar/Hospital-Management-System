using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Emergency;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class EmergencyService : IEmergencyService
{
    private readonly HospitalManagementSContext _context;

    public EmergencyService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<EmergencyTriageVM>> GetAllActiveErCasesAsync()
    {
        return await _context.Set<EmergencyTriage>()
            .AsNoTracking()
            .Where(e => e.IsActive)
            .Include(e => e.Patient)
            .Include(e => e.AttendingDoctor)
            .OrderBy(e => e.EsiLevel) // ESI Level 1 (Most Urgent) on top
            .ThenByDescending(e => e.CreatedAt)
            .Select(e => new EmergencyTriageVM
            {
                Id = e.Id,
                PatientId = e.PatientId,
                PatientName = e.Patient != null ? e.Patient.PName : "N/A",
                MRN = e.Patient != null ? e.Patient.MRN : null,
                ArrivalMode = e.ArrivalMode,
                EsiLevel = e.EsiLevel,
                ChiefComplaint = e.ChiefComplaint,
                ErBedNumber = e.ErBedNumber,
                DoctorName = e.AttendingDoctor != null ? e.AttendingDoctor.Name : "Unassigned",
                Status = e.Status,
                Outcome = e.Outcome,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<EmergencyTriageVM?> GetErCaseByIdAsync(int id)
    {
        var e = await _context.Set<EmergencyTriage>()
            .AsNoTracking()
            .Include(x => x.Patient)
            .Include(x => x.AttendingDoctor)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (e == null) return null;

        return new EmergencyTriageVM
        {
            Id = e.Id,
            PatientId = e.PatientId,
            PatientName = e.Patient != null ? e.Patient.PName : "N/A",
            MRN = e.Patient != null ? e.Patient.MRN : null,
            ArrivalMode = e.ArrivalMode,
            EsiLevel = e.EsiLevel,
            ChiefComplaint = e.ChiefComplaint,
            HeartRate = e.HeartRate,
            BloodPressure = e.BloodPressure,
            Temperature = e.Temperature,
            OxygenSaturation = e.OxygenSaturation,
            ErBedNumber = e.ErBedNumber,
            DoctorName = e.AttendingDoctor != null ? e.AttendingDoctor.Name : "Unassigned",
            Status = e.Status,
            Outcome = e.Outcome,
            CreatedAt = e.CreatedAt
        };
    }

    public async Task<bool> CreateErCaseAsync(EmergencyTriageVM model, int userId)
    {
        var erCase = new EmergencyTriage
        {
            PatientId = model.PatientId,
            ArrivalMode = model.ArrivalMode,
            EsiLevel = model.EsiLevel,
            ChiefComplaint = model.ChiefComplaint,
            HeartRate = model.HeartRate,
            BloodPressure = model.BloodPressure,
            Temperature = model.Temperature,
            OxygenSaturation = model.OxygenSaturation,
            ErBedNumber = model.ErBedNumber,
            AttendingDoctorId = model.AttendingDoctorId,
            Status = "Triaged",
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<EmergencyTriage>().Add(erCase);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateErStatusAndOutcomeAsync(int id, string status, string outcome, int userId)
    {
        var erCase = await _context.Set<EmergencyTriage>().FindAsync(id);
        if (erCase == null) return false;

        erCase.Status = status;
        erCase.Outcome = outcome;
        erCase.UpdatedAt = DateTime.Now;
        erCase.UpdatedBy = userId;

        if (status == "Discharged" || status == "Admitted")
        {
            erCase.IsActive = false; // Archive from active ER queue
        }

        await _context.SaveChangesAsync();
        return true;
    }
}