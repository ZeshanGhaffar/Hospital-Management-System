using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IDesignationService
{
    Task<List<Designation>> GetAllActiveAsync();
    Task<Designation?> GetByIdAsync(int id);
    Task<Designation> CreateAsync(Designation designation, int userId);
    Task<Designation?> UpdateAsync(int id, Designation designation, int userId);
    Task<bool> DeleteAsync(int id, int userId);
}