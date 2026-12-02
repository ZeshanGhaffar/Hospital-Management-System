using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;
using Hospital.Shared.ViewModels.Department;
using Hospital.Shared.ViewModels.Specialization;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class DepartmentService : IDepartmentService
{
    private readonly HospitalManagementSContext _context;

    public DepartmentService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentListVM>> GetAllAsync()
    {
        var departments = await _context.department.ToListAsync();
        var result = new List<DepartmentListVM>();

        foreach (var dept in departments)
        {
            string? headDoctorName = null;
            int doctorCount = await _context.doctor.CountAsync(d => d.DepartmentId == dept.Id && d.IsDeleted == false);

            if (dept.DepartmentHeadStaffId.HasValue && dept.DepartmentHeadStaffId.Value > 0)
            {
                //  1. Check karein kya Head ID Non-Doctor Staff table mein milti hai (HR, Admin, etc.)
                bool isNonDoctorStaff = await _context.staffMember
                    .AnyAsync(s => s.Id == dept.DepartmentHeadStaffId && s.IsDeleted == 0 && s.Designation != "Doctor");

                if (isNonDoctorStaff)
                {
                    // Non-Clinical / Staff Head Name
                    headDoctorName = await _context.staffMember
                        .Where(s => s.Id == dept.DepartmentHeadStaffId && s.IsDeleted == 0)
                        .Select(s => s.Name + " (" + s.Designation + ")")
                        .FirstOrDefaultAsync();
                }
                else
                {
                    //  2. Agar Staff nahi hai, toh Doctor table se Head Name layein (Bhalay Department Doctor Count zero hi kyun na ho!)
                    headDoctorName = await _context.doctor
                        .Where(doc => (doc.Id == dept.DepartmentHeadStaffId || doc.StaffId == dept.DepartmentHeadStaffId) && doc.IsDeleted == false)
                        .Select(doc => doc.Name)
                        .FirstOrDefaultAsync();
                }
            }

            result.Add(new DepartmentListVM
            {
                Id = dept.Id,
                Name = dept.Name,
                Description = dept.Description,
                HeadDoctorName = headDoctorName,
                DoctorCount = doctorCount,
                IsActive = dept.IsActive
            });
        }

        return result;
    }
    public async Task<DepartmentDetailsVM?> GetByIdAsync(int id)
    {
        var dept = await _context.department.FirstOrDefaultAsync(d => d.Id == id);
        if (dept == null) return null;

        string? headDoctorName = null;

        if (dept.DepartmentHeadStaffId.HasValue && dept.DepartmentHeadStaffId.Value > 0)
        {
            //  1. Check karein agar department Non-Clinical (Administrative/HR) hai
            // ya Doctors count 0 hai: Lazmi StaffMember table se fetch hoga
            bool isClinicalDept = await _context.doctor.AnyAsync(d => d.DepartmentId == id && d.IsDeleted == false);

            if (!isClinicalDept)
            {
                // Non-Clinical Dept -> Strictly search in StaffMember table only
                headDoctorName = await _context.staffMember
                    .Where(s => s.Id == dept.DepartmentHeadStaffId && s.IsDeleted == 0)
                    .Select(s => s.Name + " (" + s.Designation + ")")
                    .FirstOrDefaultAsync();
            }

            //  2. Agar phir bhi null hai ya Clinical Dept hai, tab Doctor Table search karein
            if (string.IsNullOrEmpty(headDoctorName))
            {
                headDoctorName = await _context.doctor
                    .Where(doc => (doc.Id == dept.DepartmentHeadStaffId || doc.StaffId == dept.DepartmentHeadStaffId) && doc.IsDeleted == false)
                    .Select(doc => doc.Name)
                    .FirstOrDefaultAsync();
            }
        }

        var doctors = await _context.doctor
            .Where(d => d.DepartmentId == id && d.IsDeleted ==  false)
            .Select(d => new DoctorBasicVM
            {
                Id = d.Id,
                Name = d.Name,
                IsActive = d.IsActive
            })
            .ToListAsync();

        var staffMembers = await _context.staffMember
            .Where(s => s.DepartmentId == id && s.IsDeleted == 0 && s.Designation != "Doctor")
            .Select(s => new StaffBasicVM
            {
                Id = s.Id,
                Name = s.Name,
                Designation = s.Designation,
                PhoneNo = s.PhoneNo,
                IsActive = s.IsActive
            })
            .ToListAsync();

        return new DepartmentDetailsVM
        {
            Department = new DepartmentListVM
            {
                Id = dept.Id,
                Name = dept.Name,
                Description = dept.Description,
                HeadDoctorName = headDoctorName,
                DoctorCount = doctors.Count,
                IsActive = dept.IsActive
            },
            Doctors = doctors,
            StaffMembers = staffMembers
        };
    }
    public async Task<DepartmentEditVM?> GetForEditAsync(int id)
    {
        var dept = await _context.department.FirstOrDefaultAsync(d => d.Id == id);
        if (dept == null) return null;

        //  Agar department mein koi Doctors assigned nahi hain -> yeh Non-Clinical Dept hai
        bool isClinical = await _context.doctor.AnyAsync(doc => doc.DepartmentId == id && doc.IsDeleted == false);

        return new DepartmentEditVM
        {
            Id = dept.Id,
            Name = dept.Name,
            Description = dept.Description,
            DepartmentHeadStaffId = dept.DepartmentHeadStaffId,
            IsActive = dept.IsActive,
            IsClinical = isClinical
        };
    }

    public async Task<Department> CreateAsync(Department dept, int userId)
    {
        dept.IsActive = true;
        dept.CreatedAt = DateTime.Now;
        dept.UpdatedAt = DateTime.Now;
        dept.CreatedBy = userId;
        dept.UpdatedBy = userId;

        _context.department.Add(dept);
        await _context.SaveChangesAsync();

        return dept;
    }


    public async Task<Department?> UpdateAsync(int id, Department dept, int userId)
    {
        var existing = await _context.department.FindAsync(id);

        if (existing == null)
            return null;

        existing.Name = dept.Name;
        existing.Description = dept.Description;
        existing.DepartmentHeadStaffId = dept.DepartmentHeadStaffId;
        existing.IsActive = dept.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return existing;
    }

    

    public async Task<bool> DeleteAsync(int id)
    {
        var dept = await _context.department.FindAsync(id);
        if (dept == null) return false;

        // Check koi Doctor is Department mein assigned to nahi
        var inUse = await _context.doctor.AnyAsync(d => d.DepartmentId == id);
        if (inUse) return false;

        dept.IsActive = false;
        dept.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return true;
    }
}