using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IVisitService
{
    Task<int> CreateActiveVisitAsync(int patientId, int doctorId, int? chargeCaptureId, string? symptoms = null);
    Task<Visit?> GetVisitByIdAsync(int visitId);
}
