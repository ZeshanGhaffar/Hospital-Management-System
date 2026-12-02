using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface IHRService
{
    Task<List<DutyRoster>> GetRostersAsync(DateTime date);
    Task<bool> AssignRosterAsync(DutyRoster roster);
    Task<bool> MarkAttendanceAsync(StaffAttendance attendance);
    Task<List<StaffAttendance>> GetAttendanceReportAsync(DateTime date);
    Task<StaffPayroll> CalculateAndGeneratePayrollAsync(int staffId, int month, int year, decimal basicSalary, decimal allowances, decimal deductions);
    Task<List<StaffPayroll>> GetPayrollsAsync();
}