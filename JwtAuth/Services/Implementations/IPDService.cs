using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class IPDService : IIPDService
{
    private readonly HospitalManagementSContext _context;
    public IPDService(HospitalManagementSContext context) => _context = context;

    public async Task<IEnumerable<IPDAdmission>> GetAllAdmissionsAsync() =>
        await _context.Set<IPDAdmission>()
            .Include(a => a.Patient)
            .Include(a => a.Room)
            .Where(a => a.IsActive)
            .ToListAsync();

    public async Task<IPDAdmission?> GetAdmissionByIdAsync(int id) =>
        await _context.Set<IPDAdmission>()
            .Include(a => a.Patient)
            .Include(a => a.Room)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<bool> AdmitPatientAsync(IPDAdmission admission)
    {
        // Room availability update
        var room = await _context.Rooms.FindAsync(admission.RoomId);
        if (room == null || !room.IsAvailable) return false;

        room.IsAvailable = false; // Mark room/bed occupied
        _context.Rooms.Update(room);

        _context.Set<IPDAdmission>().Add(admission);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateChartAsync(IPDChart chart)
    {
        _context.Set<IPDChart>().Add(chart);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<IPDChart>> GetChartsByAdmissionIdAsync(int admissionId) =>
        await _context.Set<IPDChart>()
            .Where(c => c.IPDAdmissionId == admissionId)
            .OrderByDescending(c => c.RecordedDate)
            .ToListAsync();

    public async Task<bool> DischargePatientAsync(int id, string dischargeSummary)
    {
        var admission = await _context.Set<IPDAdmission>().FindAsync(id);
        if (admission == null) return false;

        admission.Status = "Discharged";
        admission.DischargeDate = DateTime.Now;
        admission.DischargeSummary = dischargeSummary;

        // Free up the room
        var room = await _context.Rooms.FindAsync(admission.RoomId);
        if (room != null)
        {
            room.IsAvailable = true;
            _context.Rooms.Update(room);
        }

        _context.Set<IPDAdmission>().Update(admission);
        return await _context.SaveChangesAsync() > 0;
    }
}