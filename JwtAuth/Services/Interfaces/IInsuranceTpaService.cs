using Hospital.Shared.ViewModels.Insurance;

namespace JwtAuth.Services.Interfaces;

public interface IInsuranceTpaService
{
    Task<InsuranceDashboardVM> GetDashboardAsync();
    Task<bool> CreatePanelAsync(InsurancePanelVM model, int userId);
    Task<bool> EnrollPolicyAsync(PatientPolicyVM model, int userId);
    Task<(bool Success, string Message)> VerifyPolicyAsync(int policyId, string status, int userId);
    Task<(bool Success, string Message)> CreatePreAuthClaimAsync(InsuranceClaimVM model, int userId);
    Task<(bool Success, string Message)> ProcessClaimDecisionAsync(int claimId, string decision, decimal approvedAmount, string? remarks, int userId);
}