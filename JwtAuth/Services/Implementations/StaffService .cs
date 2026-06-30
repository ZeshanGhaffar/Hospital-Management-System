using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class StaffService : IStaffService
{
    private readonly HospitalManagementSContext _context;

    public StaffService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<StaffMember>> GetAllAsync()
    {
        return await _context.staffMember.Where(s => s.IsDeleted == 0).ToListAsync();
    }

    public async Task<StaffMember?> GetByIdAsync(int id)
    {
        return await _context.staffMember.FirstOrDefaultAsync(s => s.Id == id && s.IsDeleted == 0);
    }

    public async Task<StaffMember> CreateAsync(StaffMember staff, int userId)
    {
        // Audit/system fields (NOT NULL)
        staff.CreatedAt = DateTime.Now;
        staff.UpdatedAt = DateTime.Now;
        staff.CreatedBy = userId;
        staff.UpdatedBy = userId;
        staff.IsActive = true;
        staff.IsDeleted = 0;

        // Defensive defaults for NOT NULL columns
        if (string.IsNullOrEmpty(staff.Name))
            staff.Name = "Unknown";

        if (!staff.Age.HasValue)
            staff.Age = 0; // default age

        if (string.IsNullOrEmpty(staff.Gender))
            staff.Gender = "N/A";

        if (string.IsNullOrEmpty(staff.PhoneNo))
            staff.PhoneNo = "N/A";

        if (string.IsNullOrEmpty(staff.CNIC))
            staff.CNIC = "N/A";

        if (string.IsNullOrEmpty(staff.Email))
            staff.Email = "N/A";

        if (string.IsNullOrEmpty(staff.Address))
            staff.Address = "N/A";

        if (string.IsNullOrEmpty(staff.Qualification))
            staff.Qualification = "N/A";

        if (string.IsNullOrEmpty(staff.Designation))
            staff.Designation = "N/A";

        if (!staff.JoiningDate.HasValue)
            staff.JoiningDate = DateTime.Now;

        _context.staffMember.Add(staff);
        await _context.SaveChangesAsync();
        return staff;
    }

    public async Task<StaffMember?> UpdateAsync(int id, StaffMember staff, int userId)
    {
        var existing = await _context.staffMember.FindAsync(id);
        if (existing == null || existing.IsDeleted == 1) return null;

        // Update editable fields with safe defaults
        existing.Name = string.IsNullOrEmpty(staff.Name) ? existing.Name : staff.Name;
        existing.Age = staff.Age ?? existing.Age;
        existing.Gender = string.IsNullOrEmpty(staff.Gender) ? existing.Gender : staff.Gender;
        existing.PhoneNo = string.IsNullOrEmpty(staff.PhoneNo) ? existing.PhoneNo : staff.PhoneNo;
        existing.CNIC = string.IsNullOrEmpty(staff.CNIC) ? existing.CNIC : staff.CNIC;
        existing.Email = string.IsNullOrEmpty(staff.Email) ? existing.Email : staff.Email;
        existing.Address = string.IsNullOrEmpty(staff.Address) ? existing.Address : staff.Address;
        existing.Qualification = string.IsNullOrEmpty(staff.Qualification) ? existing.Qualification : staff.Qualification;
        existing.Designation = string.IsNullOrEmpty(staff.Designation) ? existing.Designation : staff.Designation;
        existing.JoiningDate = staff.JoiningDate ?? existing.JoiningDate;

        existing.IsActive = staff.IsActive;

        // Audit fields
        existing.UpdatedAt = DateTime.Now;
        existing.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        return existing;
    }


    public async Task<bool> DeleteAsync(int id)
    {
        var staff = await _context.staffMember.FindAsync(id);
        if (staff == null) return false;

        staff.IsDeleted = 1;
        await _context.SaveChangesAsync();
        return true;
    }
}
