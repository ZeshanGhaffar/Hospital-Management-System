using Hospital.Shared.ViewModels.Doctor;

namespace JwtAuth.Services.Interfaces;

public interface IConsultationService
{
    Task<(bool Success, int PrescriptionId, string Message)> SaveOrSignPrescriptionAsync(SavePrescriptionRequest request, int userId);
}