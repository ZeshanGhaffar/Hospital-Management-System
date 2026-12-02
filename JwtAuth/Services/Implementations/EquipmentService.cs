using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class EquipmentService : IEquipmentService
{
    private readonly HospitalManagementSContext _context;
    public EquipmentService(HospitalManagementSContext context) => _context = context;

    public async Task<IEnumerable<Equipment>> GetAllEquipmentsAsync() =>
        await _context.Equipments.Include(e => e.Department).Where(e => e.IsActive).ToListAsync();

    public async Task<Equipment?> GetEquipmentByIdAsync(int id) =>
        await _context.Equipments.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);

    public async Task<bool> CreateEquipmentAsync(Equipment equipment)
    {
        _context.Equipments.Add(equipment);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateEquipmentAsync(Equipment equipment)
    {
        var existingEq = await _context.Equipments.FindAsync(equipment.Id);
        if (existingEq == null) return false;

        existingEq.EquipmentName = equipment.EquipmentName;
        existingEq.SerialNumber = equipment.SerialNumber;
        existingEq.DepartmentId = equipment.DepartmentId;
        existingEq.Status = equipment.Status;
        existingEq.PurchaseDate = equipment.PurchaseDate;

        _context.Equipments.Update(existingEq);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteEquipmentAsync(int id)
    {
        var eq = await _context.Equipments.FindAsync(id);
        if (eq == null) return false;

        eq.IsActive = false; // Enterprise Soft Delete Standard
        _context.Equipments.Update(eq);
        return await _context.SaveChangesAsync() > 0;
    }
}