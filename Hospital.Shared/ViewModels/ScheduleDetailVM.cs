using Hospital.Shared.Models;
using Hospital.Shared.ViewModels;

namespace HospMSmvc.ViewModels
{
    public class ScheduleDetailVM
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        public DateTime? CustomDate { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int SlotDurationMinutes { get; set; }

        public int MaxPatientsPerSlot { get; set; }

        public bool IsAvailable { get; set; }

        public int? DayOfWeek { get; set; }

        public int? DayOfMonth { get; set; }

        public string ScheduleType { get; set; }

        public string DisplayDate { get; set; }

        public string DisplayStartTime { get; set; }
        public string DisplayEndTime { get; set; }


        public List<BreakVM> ScheduleBreaks { get; set; } = new();

    }
}
