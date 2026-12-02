using Hospital.Shared.ViewModels.BloodBank;

namespace JwtAuth.Services.Interfaces;

public interface IBloodBankService
{
    Task<BloodBankDashboardVM> GetDashboardDataAsync();
    Task<bool> RegisterDonorAsync(BloodDonorVM model, int userId);
    Task<bool> AddBloodBagAsync(BloodBagVM model, int userId);
    Task<bool> CreateIssueRequestAsync(BloodIssueRequestVM model, int userId);
    Task<(bool Success, string Message)> CrossMatchAndIssueBagAsync(int requestId, int bagId, int userId);
}