using Hospital.Shared.ViewModels.Op_Th___Surgical_Management;

namespace JwtAuth.Services.Interfaces;

public interface IOTService
{
    Task<List<SurgeryBookingVM>> GetAllSurgeriesAsync();
    Task<SurgeryBookingVM?> GetSurgeryByIdAsync(int id);
    Task<bool> CreateSurgeryBookingAsync(SurgeryBookingVM model, int userId);
    Task<bool> UpdateSurgeryStatusAsync(int id, string status, int userId);
    Task<bool> SaveTheatreLogAsync(TheatreLogUpdateVM model, int userId);
}