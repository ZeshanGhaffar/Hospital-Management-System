using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Analytics;

public class WaitTimeAnalyticsVM
{
    public double AverageWaitTimeMinutes { get; set; }
    public double AverageConsultationTimeMinutes { get; set; }
    public int TotalProcessedPatients { get; set; }
    public List<WaitTimeByDoctorVM> DoctorWaitTimes { get; set; } = new();
}