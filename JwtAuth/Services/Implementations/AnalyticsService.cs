using Hospital.Shared.ViewModels.Analytics;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

    public class AnalyticsService : IAnalyticsService
    {
        private readonly HospitalManagementSContext _context;

        public AnalyticsService(HospitalManagementSContext context)
        {
            _context = context;
        }

    public async Task<AnalyticsDashboardVM> GetDashboardAnalyticsAsync(DateTime? startDate, DateTime? endDate)
    {
        DateTime fromDate = startDate?.Date ?? DateTime.Today.AddDays(-30);
        DateTime toDate = endDate?.Date ?? DateTime.Today;

        var result = new AnalyticsDashboardVM();

        // 1. Doctor Revenue & Patient Count (Optimized Database-Side Grouping)
        result.DoctorRevenues = await _context.prescription
            .Where(p => p.CreatedAt.Date >= fromDate && p.CreatedAt.Date <= toDate && p.Status == "Signed")
            .GroupBy(p => p.DoctorId)
            .Select(g => new DoctorRevenueVM
            {
                DoctorId = g.Key,
                DoctorName = _context.doctor.Where(d => d.Id == g.Key).Select(d => d.Name).FirstOrDefault() ?? "Unknown",
                Specialization = _context.doctor.Where(d => d.Id == g.Key)
                    .Select(d => d.Department.Name).FirstOrDefault() ?? "General",
                PatientCount = g.Count(),
                TotalRevenue = _context.ChargeCaptures
                    .Where(c => c.DoctorId == g.Key && c.CreatedAt.Date >= fromDate && c.CreatedAt.Date <= toDate)
                    .Sum(c => (decimal?)c.TotalAmount) ?? 0
            }).ToListAsync();

        // 2. Slot Utilization Report (Optimized Grouping by Hour)
        result.SlotUtilizations = await _context.appointment
            .Where(a => a.AppointmentDate.Date >= fromDate && a.AppointmentDate.Date <= toDate)
            .GroupBy(a => a.SlotStartTime.Hour < 12 ? "Morning OPD" : "Evening OPD")
            .Select(g => new SlotUtilizationVM
            {
                SlotName = g.Key,
                TotalBooked = g.Count(),
                CompletedVisits = g.Count(x => x.Status == "Completed"),
                OccupancyRatePercentage = g.Count() > 0 ? Math.Round((double)g.Count(x => x.Status == "Completed") / g.Count() * 100, 2) : 0
            }).ToListAsync();

        return result;
    }
}
