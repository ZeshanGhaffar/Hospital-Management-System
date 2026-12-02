using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Staff;

namespace JwtAuth.Services.Interfaces;

public interface IStaffService
{
    Task<List<StaffListVM>> GetAllAsync();
    Task<StaffMember?> GetByIdAsync(int id);
    Task<StaffMember> CreateAsync(StaffMember staff, int userId);
    Task<StaffMember?> UpdateAsync(int id, StaffMember staff, int userId);
    Task<bool> DeleteAsync(int id, int userId);

    Task<List<StaffMember>> GetDoctorStaffAsync();
}
