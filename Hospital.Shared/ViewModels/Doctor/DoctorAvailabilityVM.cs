using Hospital.Shared.Models;
using HospMSmvc.ViewModels;

namespace Hospital.Shared.ViewModels.Doctor;

public class DoctorAvailabilityVM
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; }
    public string Specialization { get; set; }

    public bool IsAvailableToday { get; set; }

    public DateTime? NextAvailableDate { get; set; }

    public ScheduleDetailsVM NearestSlot { get; set; }

    public DateTime? ScheduleDate { get; set; }


}
