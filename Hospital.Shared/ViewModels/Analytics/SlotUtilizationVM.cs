using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Analytics;

public class SlotUtilizationVM
{
    public string SlotName { get; set; } = string.Empty; // Morning OPD / Evening OPD
    public int TotalBooked { get; set; }
    public int CompletedVisits { get; set; }
    public double OccupancyRatePercentage { get; set; }
}