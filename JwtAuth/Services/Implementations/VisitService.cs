using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class VisitService : IVisitService
{
    private readonly HospitalManagementSContext _context;

    public VisitService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<int> CreateActiveVisitAsync(int patientId, int doctorId, int? chargeCaptureId, string? symptoms = null)
    {
        // Agar chargeCaptureId 0 hai to usko null kar dein taakay FK crash na ho
        int? validChargeCaptureId = (chargeCaptureId.HasValue && chargeCaptureId.Value > 0) ? chargeCaptureId : null;

        var visit = new Visit
        {
            PatientId = patientId,
            DoctorId = (doctorId > 0) ? doctorId : null,
            ChargeCaptureId = validChargeCaptureId,
            VisitDate = DateTime.Now,
            Symptoms = symptoms?.Length > 200 ? symptoms.Substring(0, 195) + "..." : (symptoms ?? "OPD Consultation"),
            Status = "Active",
            CreatedAt = DateTime.Now
        };

        await _context.visit.AddAsync(visit);
        await _context.SaveChangesAsync();

        return visit.Id;
    }

    public async Task<Visit?> GetVisitByIdAsync(int visitId)
    {
        return await _context.visit
            .Include(v => v.Patient)
            .Include(v => v.ChargeCapture)
            .FirstOrDefaultAsync(v => v.Id == visitId);
    }
}