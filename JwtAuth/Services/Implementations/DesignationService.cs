using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class DesignationService : IDesignationService
{
    private readonly HospitalManagementSContext _context;

    public DesignationService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<Designation>> GetAllActiveAsync()
    {
        return await _context.designation
            .Where(x => x.IsDeleted == 0 && x.IsActive)
            .OrderBy(x => x.Title)
            .ToListAsync();
    }

    public async Task<Designation?> GetByIdAsync(int id)
    {
        return await _context.designation.FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == 0);

    }

    public async Task<Designation> CreateAsync(Designation designation, int userId)
    {
        bool exists = await _context.designation.AnyAsync(x => x.IsDeleted == 0 && x.Title.ToLower() == designation.Title.ToLower());

        if (exists)
            throw new Exception("Designation with this title already exists.");

        designation.CreatedAt = DateTime.UtcNow;
        designation.UpdatedAt = DateTime.UtcNow;
        designation.CreatedBy = userId;
        designation.UpdatedBy = userId;
        designation.IsActive = true;
        designation.IsDeleted = 0;

        _context.designation.Add(designation);
        await _context.SaveChangesAsync();
        return designation;
    }

    public async Task<Designation?> UpdateAsync(int id, Designation designation, int userId)
    {
        var existing = await GetByIdAsync(id);
        if (existing == null) return null;

        existing.Title = designation.Title;
        existing.Description = designation.Description;
        existing.IsActive = designation.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var existing = await GetByIdAsync(id);
        if (existing == null) return false;

        existing.IsDeleted = 1;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        return true;
    }
}