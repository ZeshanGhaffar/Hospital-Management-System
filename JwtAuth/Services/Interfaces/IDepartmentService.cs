using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Department;

namespace JwtAuth.Services.Interfaces;

public interface IDepartmentService
{
    Task<List<DepartmentListVM>> GetAllAsync();
    Task<DepartmentDetailsVM?> GetByIdAsync(int id);
    Task<DepartmentEditVM?> GetForEditAsync(int id);
    Task<Department> CreateAsync(Department dept, int userId);
    Task<Department?> UpdateAsync(int id, Department dept, int userId);
    Task<bool> DeleteAsync(int id);
}
