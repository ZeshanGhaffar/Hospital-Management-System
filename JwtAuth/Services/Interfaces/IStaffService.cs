using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IStaffService
{
    Task<List<StaffMember>> GetAllAsync();
    Task<StaffMember?> GetByIdAsync(int id);
    Task<StaffMember> CreateAsync(StaffMember staff, int userId);
    Task<StaffMember?> UpdateAsync(int id, StaffMember staff, int userId);
    Task<bool> DeleteAsync(int id);
}
