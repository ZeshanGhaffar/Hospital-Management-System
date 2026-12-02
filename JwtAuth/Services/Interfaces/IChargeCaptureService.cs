using Hospital.Shared.DTO;
using Hospital.Shared.ViewModels.Billing;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JwtAuth.Services.Interfaces;

public interface IChargeCaptureService
{
    // Auto & Manual Creation
    Task<int> CreateChargeCaptureFromPrescriptionAsync(int prescriptionId, int userId);
    Task<ChargeCaptureDTO> CreateManualChargeCaptureAsync(AddChargeCaptureItemDTO dto, int userId);

    // Read Operations
    Task<List<ChargeCaptureDTO>> GetPendingChargeCapturesAsync();
    Task<ChargeCaptureDTO?> GetChargeCaptureByIdAsync(int chargeCaptureId);
    Task<List<ChargeCaptureDTO>> GetChargeCapturesByPatientIdAsync(int patientId);
    Task<List<ChargeCaptureDTO>> GetChargeCapturesByDateRangeAsync(DateTime startDate, DateTime endDate, string? status = null);
    Task<List<ChargeCaptureDTO>> GetChargeCaptureHistoryAsync();

    // Item Level Operations (Manual Edits)
    Task<bool> AddItemToChargeCaptureAsync(int chargeCaptureId, ChargeCaptureItemDTO dto);
    Task<bool> RemoveItemFromChargeCaptureAsync(int chargeCaptureId, int itemId);
    Task<bool> UpdateItemQuantityOrPriceAsync(int itemId, decimal quantity, decimal unitPrice);

    // Workflow & Status Updates
    //Task<bool> UpdateChargeStatusAsync(int chargeCaptureId, string status, int userId);
    Task<bool> ApplyDiscountToChargeAsync(int chargeCaptureId, decimal discountAmount, string reason, int userId);
    Task<bool> CancelOrVoidChargeCaptureAsync(int chargeCaptureId, string reason, int userId);

    Task<ChargeCaptureDTO> CreateMultiItemChargeCaptureAsync(CreateChargeCaptureViewModel model, int userId);
    Task<decimal> GetTariffPriceAsync(string itemType, int itemId, string paymentCategory);
    Task<List<AddChargeCaptureItemDTO>> GetPackageItemsAsync(int packageId);
    Task<ChargeCaptureDTO> CreateEnterpriseChargeCaptureAsync(CreateChargeCaptureViewModel model, int userId);
    Task<int> CreateOpdConsultationChargeAsync(int appointmentId, int patientId, int doctorId, decimal amount, int userId);
    Task UpdateChargeStatusAsync(int chargeCaptureId, string status, string paymentMode, int userId);


    // Cross-Module Auto-Sync Methods (ER, Blood Bank, OT, IPD, Insurance & TPA)
    Task<int> GetOrCreatePendingChargeCaptureAsync(int patientId, int? doctorId, int userId);
    Task<bool> SyncModuleChargeAsync(SyncModuleChargeDTO dto, int userId);
    Task<(bool Success, string Message)> ApplyInsuranceClaimToChargeAsync(InsuranceSettlementSyncDTO dto, int userId);
    Task<List<InsuranceClaimSummaryDTO>> GetApprovedClaimsForPatientAsync(int patientId);


    // 🟢 NEW: Dropdown Lookup Operations
    Task<List<SelectListItem>> GetPatientsLookupAsync();
    Task<List<SelectListItem>> GetDoctorsLookupAsync();
    Task<List<SelectListItem>> GetVisitsLookupAsync();
}