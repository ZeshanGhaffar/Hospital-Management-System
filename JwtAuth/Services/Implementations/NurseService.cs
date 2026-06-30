using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Nurse;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class NurseService : INurseService
{
    private readonly HospitalManagementSContext _context;

    public NurseService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<NurseAppointmentVM>> GetTodayAppointmentsAsync(int nurseStaffId)
    {
        var staff = await _context.staffMember.FindAsync(nurseStaffId);
        var today = DateTime.Today;

        IQueryable<Appointment> query = _context.appointment
            .Where(a => a.IsActive && a.SlotStartTime.Date == today);

        // ✅ Agar Nurse ki Shift assign hai, tab us shift ke mutabiq filter karo
        // Agar Shift assign nahi hai, sab aaj ke appointments dikhao
        if (staff?.ShiftId != null)
        {
            var shift = await _context.shift.FindAsync(staff.ShiftId);

            if (shift != null)
            {
                query = query.Where(a =>
                    a.SlotStartTime.TimeOfDay >= shift.StartTime &&
                    a.SlotStartTime.TimeOfDay < shift.EndTime);
            }
        }

        var appointments = await query
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .ToListAsync();

        var result = appointments.Select(a => new NurseAppointmentVM
        {
            AppointmentId = a.Id,
            TokenNumber = a.TokenNumber ?? "",
            PatientName = a.Patient?.PName ?? "",
            PatientMRN = a.Patient?.MRN ?? "",
            PatientId = a.PatientId,
            DoctorName = a.Doctor?.Name ?? "",
            SlotTime = $"{a.SlotStartTime:hh:mm tt} - {a.SlotEndTime:hh:mm tt}",
            Status = a.Status ?? "",
            VitalsEntered = _context.vitals
                .Any(v => v.PatientId == a.PatientId &&
                          v.CreatedAt.Date == today)
        }).ToList();

        return result;
    }

    public async Task<Vitals> SaveVitalsAsync(Vitals vitals)
    {
        vitals.CreatedAt = DateTime.Now;
        vitals.UpdatedAt = DateTime.Now;
        vitals.IsActive = true;

        _context.vitals.Add(vitals);
        await _context.SaveChangesAsync();
        return vitals;
    }

    public async Task<Visit> SaveVisitAsync(Visit visit)
    {
        visit.VisitDate = DateTime.Now;
        visit.CreatedAt = DateTime.Now;

        _context.visit.Add(visit);
        await _context.SaveChangesAsync();
        return visit;
    }


    public async Task<List<Nurse>> GetAllAsync()
    {
        return await _context.nurse.Where(n => n.IsActive).ToListAsync();
    }

    public async Task<Nurse?> GetByIdAsync(int id)
    {
        return await _context.nurse.FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task<Nurse> CreateAsync(Nurse nurse, int userId)
    {
        nurse.CreatedAt = DateTime.Now;
        nurse.UpdatedAt = DateTime.Now;
        nurse.CreatedBy = userId;
        nurse.UpdatedBy = userId;
        nurse.IsActive = true;

        _context.nurse.Add(nurse);
        await _context.SaveChangesAsync();
        return nurse;
    }

    public async Task<Nurse?> UpdateAsync(int id, Nurse nurse, int userId)
    {
        var existing = await _context.nurse.FindAsync(id);
        if (existing == null) return null;

        existing.Name = nurse.Name;
        existing.CNIC = nurse.CNIC;
        existing.Gender = nurse.Gender;
        existing.PhoneNo = nurse.PhoneNo;
        existing.Email = nurse.Email;
        existing.Age = nurse.Age;
        existing.Address = nurse.Address;
        existing.Qualification = nurse.Qualification;
        existing.Department = nurse.Department;
        existing.ShiftTiming = nurse.ShiftTiming;
        existing.JoiningDate = nurse.JoiningDate;
        existing.IsActive = nurse.IsActive;

        existing.UpdatedAt = DateTime.Now;
        existing.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var nurse = await _context.nurse.FindAsync(id);
        if (nurse == null) return false;

        _context.nurse.Remove(nurse);
        await _context.SaveChangesAsync();
        return true;
    }
}
