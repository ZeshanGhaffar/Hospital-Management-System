namespace HospMSmvc.ViewModels
{
    public class NearestSlotResultVM
    {
        public bool IsAvailableToday { get; set; }

        public DateTime? ScheduleDate { get; set; }

        public string ScheduleType { get; set; }

        public string ScheduleName { get; set; }

        public ScheduleDetailsVM Slot { get; set; }
    }
}
