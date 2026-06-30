using Hospital.Shared.Models;
using HospMSmvc.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace Hospital.Shared.ViewModels.Doctor;

public class DoctorScheduleVM
{
    public int Id { get; set; }
    public int DoctorId { get; set; }

    public int ScheduleType { get; set; }

    public string Name { get; set; }

    public List<int> SelectedDays { get; set; } = new();

    //public List<DateTime?> CustomDate { get; set; } = new List<DateTime?>(new DateTime?[10]);//
    public List<DateTime?> CustomDate { get; set; } = new();

    public List<int> SelectedMonthDays { get; set; } = new();

    public int? DayOfWeek { get; set; }
    public int? DayOfMonth { get; set; }
    public bool IsLastDaysOfMonth { get; set; }
   
    public int? LastDaysCount { get; set; }

    [DisplayFormat(DataFormatString = "{0:hh\\:mm}")]
    public string StartTime { get; set; }

    [DisplayFormat(DataFormatString = "{0:hh\\:mm}")]
    public string EndTime { get; set; }
    public List<ArbitraryDateVM> ArbitraryDates { get; set; } = new();
    public int SlotDurationMinutes { get; set; }

    public string CustomDatesJson { get; set; }
    public string CustomDayTimesJson { get; set; }

    public int MaxPatientsPerSlot { get; set; }

    //--------------------
    public string? Specialization { get; set; }
    public bool IsActive { get; set; }

    public bool IsAvailable { get; set; }

    

    // Doctor ke saare schedules ek list mein
    public List<Schedule> Schedules { get; set; } = new List<Schedule>();

    public List<ScheduleDetail> ScheduleDetails { get; set; } = new();


    public string? BreaksJson { get; set; }
}