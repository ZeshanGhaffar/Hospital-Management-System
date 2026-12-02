using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Op_Th___Surgical_Management;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class OTService : IOTService
{
    private readonly HospitalManagementSContext _context;

    public OTService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<SurgeryBookingVM>> GetAllSurgeriesAsync()
    {
        return await _context.Set<SurgeryBooking>()
            .AsNoTracking()
            .Where(s => s.IsActive)
            .Include(s => s.Patient)
            .Include(s => s.Doctor)
            .OrderByDescending(s => s.ScheduledDate)
            .Select(s => new SurgeryBookingVM
            {
                Id = s.Id,
                PatientId = s.PatientId,
                PatientName = s.Patient != null ? s.Patient.PName : "N/A",
                MRN = s.Patient != null ? s.Patient.MRN : null,
                DoctorId = s.DoctorId,
                SurgeonName = s.Doctor != null ? s.Doctor.Name : "N/A",
                OperationTheaterName = s.OperationTheaterName,
                SurgeryName = s.SurgeryName,
                ScheduledDate = s.ScheduledDate,
                EstimatedDurationMinutes = s.EstimatedDurationMinutes,
                Priority = s.Priority,
                Status = s.Status,
                PreOpNotes = s.PreOpNotes
            })
            .ToListAsync();
    }

    public async Task<SurgeryBookingVM?> GetSurgeryByIdAsync(int id)
    {
        var s = await _context.Set<SurgeryBooking>()
            .AsNoTracking()
            .Include(x => x.Patient)
            .Include(x => x.Doctor)
            .Include(x => x.TheatreLog)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (s == null) return null;

        return new SurgeryBookingVM
        {
            Id = s.Id,
            PatientId = s.PatientId,
            PatientName = s.Patient != null ? s.Patient.PName : "N/A",
            MRN = s.Patient != null ? s.Patient.MRN : null,
            DoctorId = s.DoctorId,
            SurgeonName = s.Doctor != null ? s.Doctor.Name : "N/A",
            OperationTheaterName = s.OperationTheaterName,
            SurgeryName = s.SurgeryName,
            ScheduledDate = s.ScheduledDate,
            EstimatedDurationMinutes = s.EstimatedDurationMinutes,
            Priority = s.Priority,
            Status = s.Status,
            PreOpNotes = s.PreOpNotes
        };
    }

    public async Task<bool> CreateSurgeryBookingAsync(SurgeryBookingVM model, int userId)
    {
        var booking = new SurgeryBooking
        {
            PatientId = model.PatientId,
            DoctorId = model.DoctorId,
            AnesthetistId = model.AnesthetistId,
            OperationTheaterName = model.OperationTheaterName,
            SurgeryName = model.SurgeryName,
            ScheduledDate = model.ScheduledDate,
            EstimatedDurationMinutes = model.EstimatedDurationMinutes,
            Priority = model.Priority,
            Status = "Scheduled",
            PreOpNotes = model.PreOpNotes,
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<SurgeryBooking>().Add(booking);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateSurgeryStatusAsync(int id, string status, int userId)
    {
        var booking = await _context.Set<SurgeryBooking>().FindAsync(id);
        if (booking == null) return false;

        booking.Status = status;
        booking.UpdatedAt = DateTime.Now;
        booking.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SaveTheatreLogAsync(TheatreLogUpdateVM model, int userId)
    {
        var booking = await _context.Set<SurgeryBooking>().Include(b => b.TheatreLog).FirstOrDefaultAsync(b => b.Id == model.SurgeryBookingId);
        if (booking == null) return false;

        var log = booking.TheatreLog;
        if (log == null)
        {
            log = new TheatreLog
            {
                SurgeryBookingId = model.SurgeryBookingId,
                CreatedAt = DateTime.Now
            };
            _context.Set<TheatreLog>().Add(log);
        }

        log.ActualStartTime = model.ActualStartTime;
        log.ActualEndTime = model.ActualEndTime;
        log.PostOpNotes = model.PostOpNotes;
        log.Complications = model.Complications;
        log.SurgicalOutcome = model.SurgicalOutcome;
        log.RecoveryRoomShifted = model.RecoveryRoomShifted;

        booking.Status = "Completed";

        await _context.SaveChangesAsync();
        return true;
    }
}