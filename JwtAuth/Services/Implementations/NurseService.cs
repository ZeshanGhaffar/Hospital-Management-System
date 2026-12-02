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
        // 🟢 1. Local Today's Date (Time component zero/00:00:00)
        var today = DateTime.Today; // Aaj ki date (3-Aug-2026)

        // 🟢 2. Direct Query (SlotStartTime.Date se match karein)
        var appointments = await _context.appointment
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.Status != "Cancelled"
                     && a.SlotStartTime.Date >= today) // ager just aaj ki karni ha then a.SlotStartTime.Date == today 👈 Real appointment date SlotStartTime mein hai!
            .OrderBy(a => a.SlotStartTime)
            .ToListAsync();

        // 🟢 3. Patient Vitals Check (Today's Vitals)
        var patientIds = appointments.Select(a => a.PatientId).Distinct().ToList();

        var tomorrow = today.AddDays(1);
        var todayVitalsPatientIds = await _context.vitals
            .Where(v => patientIds.Contains(v.PatientId) && v.CreatedAt >= today && v.CreatedAt < tomorrow)
            .Select(v => v.PatientId)
            .ToListAsync();

        // 🟢 4. ViewModel Mapping
        var result = appointments.Select(a => new NurseAppointmentVM
        {
            AppointmentId = a.Id,
            TokenNumber = string.IsNullOrEmpty(a.TokenNumber) ? $"T-{a.Id}" : a.TokenNumber,
            PatientName = a.Patient?.PName ?? "N/A",
            PatientMRN = a.Patient?.MRN ?? "N/A",
            PatientId = a.PatientId,
            DoctorName = a.Doctor?.Name ?? "N/A",

            // Slot Time Formatting
            //SlotTime = $"{a.SlotStartTime:hh:mm tt} - {a.SlotEndTime:hh:mm tt}",  just time show Like as 	09:10 AM - 09:20 AM

            SlotTime = $"{a.SlotStartTime:dd-MMM-yyyy hh:mm tt} - {a.SlotEndTime:hh:mm tt}",
            Status = a.Status ?? "Pending",
            VitalsEntered = todayVitalsPatientIds.Contains(a.PatientId)
        }).ToList();

        return result;
    }
    //public async Task<Vitals> SaveVitalsAsync(Vitals vitals)
    //{
    //    vitals.CreatedAt = DateTime.Now;
    //    vitals.UpdatedAt = DateTime.Now;
    //    vitals.IsActive = true;

    //    _context.vitals.Add(vitals);
    //    await _context.SaveChangesAsync();
    //    return vitals;
    //}

    //public async Task<Visit> SaveVisitAsync(Visit visit)
    //{
    //    visit.VisitDate = DateTime.Now;
    //    visit.CreatedAt = DateTime.Now;

    //    _context.visit.Add(visit);
    //    await _context.SaveChangesAsync();
    //    return visit;
    //}
    public async Task<Visit> SaveVisitAsync(Visit visit)
    {
        visit.VisitDate = DateTime.Now;
        visit.CreatedAt = DateTime.Now;
        visit.Status = string.IsNullOrEmpty(visit.Status) ? "Active" : visit.Status;

        // Foreign key 0 checks
        if (visit.DoctorId <= 0) visit.DoctorId = null;
        if (visit.ChargeCaptureId <= 0) visit.ChargeCaptureId = null;

        // Database nvarchar(200) truncation check
        if (!string.IsNullOrEmpty(visit.Symptoms) && visit.Symptoms.Length > 200)
        {
            visit.Symptoms = visit.Symptoms.Substring(0, 195) + "...";
        }

        await _context.visit.AddAsync(visit);
        await _context.SaveChangesAsync();
        return visit;
    }

    public async Task<Vitals> SaveVitalsAsync(Vitals vitals)
    {
        vitals.CreatedAt = DateTime.Now;
        vitals.UpdatedAt = DateTime.Now;
        vitals.IsActive = true;

        await _context.vitals.AddAsync(vitals);
        await _context.SaveChangesAsync();
        return vitals;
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

    public async Task<List<Visit>> GetActiveVisitsAsync()
    {
        return await _context.visit
            .Where(v => v.Status == "Active")
            .Include(v => v.Patient)
            
            .ToListAsync();
    }
}
