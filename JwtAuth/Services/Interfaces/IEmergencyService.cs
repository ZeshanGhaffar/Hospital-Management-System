using Hospital.Shared.ViewModels.Emergency;

namespace JwtAuth.Services.Interfaces;

public interface IEmergencyService
{
    Task<List<EmergencyTriageVM>> GetAllActiveErCasesAsync();
    Task<EmergencyTriageVM?> GetErCaseByIdAsync(int id);
    Task<bool> CreateErCaseAsync(EmergencyTriageVM model, int userId);
    Task<bool> UpdateErStatusAndOutcomeAsync(int id, string status, string outcome, int userId);
}