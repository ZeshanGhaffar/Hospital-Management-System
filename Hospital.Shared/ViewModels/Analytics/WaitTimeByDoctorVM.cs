using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Analytics;

public class WaitTimeByDoctorVM
{
    public string DoctorName { get; set; } = string.Empty;
    public double AvgWaitMinutes { get; set; }
}
