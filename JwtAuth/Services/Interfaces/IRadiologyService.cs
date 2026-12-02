using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using Hospital.Shared.ViewModels.Radiology;

namespace JwtAuth.Services.Interfaces;

public interface IRadiologyService
{
    Task<List<RadiologyQueueVM>> GetPendingRadiologyOrdersAsync();
    Task<RadiologyQueueVM?> GetRadiologyOrderDetailsAsync(int radiologyOrderId);
    Task<bool> UploadReportAndImageAsync(UploadReportRequest request, int userId);
    Task<List<RadiologyQueueVM>> GetCompletedRadiologyHistoryAsync();
    Task<RadiologyQueueVM?> GetRadiologyReportForPrintAsync(int radiologyOrderId);
    Task CreateRadiologyOrderFromPrescriptionAsync(Prescription prescription, Appointment appointment, SavePrescriptionRequest request, int userId);
}