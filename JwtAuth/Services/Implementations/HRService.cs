using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class HRService : IHRService
{
    private readonly HospitalManagementSContext _context;

    public HRService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<List<DutyRoster>> GetRostersAsync(DateTime date)
    {
        return await _context.DutyRosters
            .Where(r => r.DutyDate.Date == date.Date && r.IsActive)
            .ToListAsync();
    }

    public async Task<bool> AssignRosterAsync(DutyRoster roster)
    {
        _context.DutyRosters.Add(roster);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> MarkAttendanceAsync(StaffAttendance attendance)
    {
        var existing = await _context.StaffAttendances
            .FirstOrDefaultAsync(a => a.StaffId == attendance.StaffId && a.AttendanceDate.Date == attendance.AttendanceDate.Date);

        if (existing != null)
        {
            existing.CheckInTime = attendance.CheckInTime ?? existing.CheckInTime;
            existing.CheckOutTime = attendance.CheckOutTime ?? existing.CheckOutTime;
            existing.Status = attendance.Status;
        }
        else
        {
            _context.StaffAttendances.Add(attendance);
        }

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<StaffAttendance>> GetAttendanceReportAsync(DateTime date)
    {
        return await _context.StaffAttendances
            .Where(a => a.AttendanceDate.Date == date.Date)
            .ToListAsync();
    }

    public async Task<StaffPayroll> CalculateAndGeneratePayrollAsync(int staffId, int month, int year, decimal basicSalary, decimal allowances, decimal deductions)
    {
        decimal netSalary = (basicSalary + allowances) - deductions;

        var payroll = new StaffPayroll
        {
            StaffId = staffId,
            Month = month,
            Year = year,
            BasicSalary = basicSalary,
            Allowances = allowances,
            Deductions = deductions,
            NetSalary = netSalary,
            PaymentStatus = "Unpaid",
            GeneratedAt = DateTime.Now
        };

        _context.StaffPayrolls.Add(payroll);
        await _context.SaveChangesAsync();
        return payroll;
    }

    public async Task<List<StaffPayroll>> GetPayrollsAsync()
    {
        return await _context.StaffPayrolls.OrderByDescending(p => p.Id).ToListAsync();
    }
}