using Hospital.Shared.ViewModels.User;

namespace JwtAuth.Services.Interfaces;

public interface IActivityLogService
{
    Task LogAsync(int userId, string actionType, string entityName);
    Task<List<ActivityLogVM>> GetAllAsync();
    Task<List<ActivityLogVM>> GetByUserAsync(int userId);
}