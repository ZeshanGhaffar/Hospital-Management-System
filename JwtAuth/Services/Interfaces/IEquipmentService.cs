using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IEquipmentService
{
    Task<IEnumerable<Equipment>> GetAllEquipmentsAsync();
    Task<Equipment?> GetEquipmentByIdAsync(int id);
    Task<bool> CreateEquipmentAsync(Equipment equipment);
    Task<bool> UpdateEquipmentAsync(Equipment equipment);
    Task<bool> DeleteEquipmentAsync(int id);
}
