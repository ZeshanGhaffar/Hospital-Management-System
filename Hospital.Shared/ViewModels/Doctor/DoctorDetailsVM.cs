using Hospital.Shared.Models;
using HospMSmvc.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class DoctorDetailsVM
{
    // ✅ Full namespace 
    public Hospital.Shared.Models.Doctor? Doctor { get; set; }

    // Schedule Statistics
    public int TotalSchedules { get; set; }
    public int ActiveSchedules { get; set; }
    public int InactiveSchedules { get; set; }

    // Appointment Statistics
    public int TotalAppointments { get; set; }
    public int TodayAppointments { get; set; }
    public int UpcomingAppointments { get; set; }
    public int CancelledAppointments { get; set; }

    public List<TimeRangeVM> BreakTimes { get; set; }
}
