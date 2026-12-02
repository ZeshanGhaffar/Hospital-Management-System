using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Analytics;

public class DoctorRevenueVM
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int PatientCount { get; set; }
    public decimal TotalRevenue { get; set; }
}