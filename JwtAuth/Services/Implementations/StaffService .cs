using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Department;
using Hospital.Shared.ViewModels.Specialization;
using Hospital.Shared.ViewModels.Staff;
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

    // 1. Get All Staff Members
    public async Task<List<StaffListVM>> GetAllAsync()
    {
        return await _context.staffMember
            .Where(x => x.IsDeleted == 0)
            .Select(s => new StaffListVM
            {
                Id = s.Id,
                Name = s.Name,
                Designation = s.Designation,
                DepartmentName = s.Department != null ? s.Department.Name : null,
                ShiftName = s.Shift != null ? s.Shift.ShiftName : null,
                PhoneNo = s.PhoneNo,
                Email = s.Email,
                IsActive = s.IsActive
            })
            .ToListAsync();
    }

    // 2. Get Staff By Id
    public async Task<StaffMember?> GetByIdAsync(int id)
    {
        return await _context.staffMember
            .FirstOrDefaultAsync(s => s.Id == id && s.IsDeleted == 0);
    }

    
    // 3. Create Staff (With Nurse Table Sync)
   
    public async Task<StaffMember> CreateAsync(StaffMember staff, int userId)
    {
        bool duplicate = await _context.staffMember.AnyAsync(x =>
            x.IsDeleted == 0 &&
            (
                (!string.IsNullOrWhiteSpace(staff.CNIC) && x.CNIC == staff.CNIC) ||
                (!string.IsNullOrWhiteSpace(staff.Email) && x.Email == staff.Email) ||
                (!string.IsNullOrWhiteSpace(staff.PhoneNo) && x.PhoneNo == staff.PhoneNo)
            ));

        if (duplicate)
        {
            throw new Exception("A staff member with the same CNIC, Email or Phone Number already exists.");
        }

        staff.CreatedAt = DateTime.UtcNow;
        staff.UpdatedAt = DateTime.UtcNow;
        staff.CreatedBy = userId;
        staff.UpdatedBy = userId;
        staff.IsDeleted = 0;
        staff.IsActive = true;

        // 1. Save in StaffMember Table
        _context.staffMember.Add(staff);
        await _context.SaveChangesAsync();

        //  2. SYNC WITH NURSE TABLE (Using String Properties)
        if (!string.IsNullOrEmpty(staff.Designation) && staff.Designation.Equals("Nurse", StringComparison.OrdinalIgnoreCase))
        {
            // Department Name Fetch Karein (String mapping ke liye)
            string? deptName = null;
            if (staff.DepartmentId.HasValue)
            {
                deptName = await _context.department
                    .Where(d => d.Id == staff.DepartmentId)
                    .Select(d => d.Name)
                    .FirstOrDefaultAsync();
            }

            // Shift Name Fetch Karein
            string? shiftName = null;
            if (staff.ShiftId.HasValue)
            {
                shiftName = await _context.shift
                    .Where(s => s.Id == staff.ShiftId)
                    .Select(s => s.ShiftName)
                    .FirstOrDefaultAsync();
            }

            var nurse = new Nurse
            {
                Name = staff.Name,
                CNIC = staff.CNIC,
                Gender = staff.Gender,
                PhoneNo = staff.PhoneNo,
                Email = staff.Email,
                Age = staff.Age,
                Address = staff.Address,
                Qualification = staff.Qualification,
                Department = deptName ?? "General",
                ShiftTiming = shiftName ?? "Morning",
                JoiningDate = staff.JoiningDate,
                IsActive = staff.IsActive,
                PNCRegistrationNo = "PNC-PENDING", // Required string field in Nurse model
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                UpdatedBy = userId
            };

            _context.nurse.Add(nurse);
            await _context.SaveChangesAsync();
        }

        return staff;
    }
    // 4. Update Staff (Fixes 'UpdateAsync' Interface Error & Syncs Doctor Table)

    // 4. Update Staff
    public async Task<StaffMember?> UpdateAsync(int id, StaffMember staff, int userId)
    {
        var existing = await _context.staffMember.FindAsync(id);
        if (existing == null || existing.IsDeleted == 1) return null;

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
        existing.ShiftId = staff.ShiftId;
        existing.DepartmentId = staff.DepartmentId;

        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        // 1. Sync with Doctor Table if Designation is Doctor
        if (string.Equals(existing.Designation, "Doctor", StringComparison.OrdinalIgnoreCase))
        {
            var doctor = await _context.doctor
                .FirstOrDefaultAsync(d => d.StaffId == existing.Id && d.IsDeleted == false);

            if (doctor != null)
            {
                doctor.DepartmentId = staff.DepartmentId;
                doctor.Name = existing.Name;
                doctor.PhoneN = existing.PhoneNo;
                doctor.Email = existing.Email;
                doctor.UpdatedAt = DateTime.UtcNow;
                doctor.UpdatedBy = userId;
            }
        }

        //  2. Sync with Nurse Table (Name, CNIC or Email match)
        if (string.Equals(existing.Designation, "Nurse", StringComparison.OrdinalIgnoreCase))
        {
            var nurse = await _context.nurse
                .FirstOrDefaultAsync(n => n.CNIC == existing.CNIC || n.Email == existing.Email || n.Name == existing.Name);

            if (nurse != null)
            {
                if (staff.DepartmentId.HasValue)
                {
                    nurse.Department = await _context.department
                        .Where(d => d.Id == staff.DepartmentId)
                        .Select(d => d.Name)
                        .FirstOrDefaultAsync() ?? nurse.Department;
                }

                if (staff.ShiftId.HasValue)
                {
                    nurse.ShiftTiming = await _context.shift
                        .Where(s => s.Id == staff.ShiftId)
                        .Select(s => s.ShiftName)
                        .FirstOrDefaultAsync() ?? nurse.ShiftTiming;
                }

                nurse.Name = existing.Name;
                nurse.PhoneNo = existing.PhoneNo;
                nurse.Email = existing.Email;
                nurse.IsActive = existing.IsActive;
                nurse.UpdatedAt = DateTime.UtcNow;
                nurse.UpdatedBy = userId;
            }
        }

        await _context.SaveChangesAsync();
        return existing;
    }

    // 5. Get Doctor Staff List
    public async Task<List<StaffMember>> GetDoctorStaffAsync()
    {
        var existingDoctorStaffIds = await _context.doctor
            .Where(d => d.IsDeleted == false)
            .Select(d => d.StaffId)
            .ToListAsync();

        return await _context.staffMember
            .Where(x => x.IsActive
                     && x.Designation == "Doctor"
                     && !existingDoctorStaffIds.Contains(x.Id))
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    // 6. Delete Staff
    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var staff = await _context.staffMember.FindAsync(id);

        if (staff == null || staff.IsDeleted == 1)
            return false;

        bool linkedDoctor = await _context.doctor.AnyAsync(d => d.StaffId == id);
        if (linkedDoctor)
        {
            throw new Exception("This staff member is linked with a Doctor profile. Remove the Doctor first.");
        }

        bool isDepartmentHead = await _context.department.AnyAsync(d => d.DepartmentHeadStaffId == id);
        if (isDepartmentHead)
        {
            throw new Exception("This staff member is assigned as Department Head. Assign another Department Head before deleting.");
        }

        staff.IsDeleted = 1;
        staff.IsActive = false;
        staff.UpdatedAt = DateTime.UtcNow;
        staff.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        return true;
    }
}