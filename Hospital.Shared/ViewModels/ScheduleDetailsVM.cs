using Hospital.Shared.Models;

namespace HospMSmvc.ViewModels;

public class ScheduleDetailsVM
{
    public int Id { get; set; }

    public string ScheduleName { get; set; }

    public string ScheduleType { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    // Doctor Info

    public string DoctorName { get; set; }
    public string DepartmentName { get; set; }

    public string Specialization { get; set; }

    public string Shift { get; set; }

    public string RoomNo { get; set; }

    public decimal? ConsultationFee { get; set; }

    public string PhoneNo { get; set; }


    public DateTime? CustomDate { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int SlotDurationMinutes { get; set; }
    public int MaxPatientsPerSlot { get; set; }

    public DateTime ScheduleDate { get; set; }

    public string DisplayDate { get; set; }
    public string DisplayStartTime { get; set; }

    public string DisplayEndTime { get; set; }


    // Statistics

    public int TotalSlots { get; set; }

    public int BookedAppointments { get; set; }

    public int RemainingSlots { get; set; }

    public int CancelledAppointments { get; set; }

    // Timing Table

    public List<ScheduleDetailVM> ScheduleDetails { get; set; } = new();


    public int ScheduleId { get; set; }

   
}
