using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Analytics;

public class AnalyticsDashboardVM
{
    public List<DoctorRevenueVM> DoctorRevenues { get; set; } = new();
    public List<SlotUtilizationVM> SlotUtilizations { get; set; } = new();
    public WaitTimeAnalyticsVM WaitTimeAnalytics { get; set; } = new();
}