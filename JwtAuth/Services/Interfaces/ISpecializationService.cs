using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Specialization;

namespace JwtAuth.Services.Interfaces;

public interface ISpecializationService
{
    Task<List<SpecializationListVM>> GetAllAsync();
    Task<SpecializationDetailsVM> GetByIdAsync(int id);
    Task<Specialization> CreateAsync(Specialization spec);
    Task<Specialization?> UpdateAsync(int id, Specialization spec);
    Task<bool> DeleteAsync(int id);

    Task<List<SpecializationListVM>> GetByDepartmentAsync(int departmentId);
}
