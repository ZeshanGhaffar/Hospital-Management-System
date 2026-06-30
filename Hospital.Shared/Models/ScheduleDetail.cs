using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models
{
    public class ScheduleDetail
    {
        public int Id { get; set; }

        public int ScheduleId { get; set; }

        public int? DayOfWeek { get; set; }

        public DateTime? SpecificDate { get; set; }

        public int? DayOfMonth { get; set; }

        public bool IsLastDaysOfMonth { get; set; }

        public int? LastDaysCount { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int SlotDurationMinutes { get; set; }

        public int MaxPatientsPerSlot { get; set; }

        public bool IsAvailable { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Schedule Schedule { get; set; }

        public DateTime? CustomDate { get; set; }


        //new
        [NotMapped]
        public string DisplayDate { get; set; }

        [NotMapped]
        public string DisplayStartTime { get; set; }

        [NotMapped]
        public string DisplayEndTime { get; set; }


        // NEW
        public virtual ICollection<ScheduleBreak> ScheduleBreaks { get; set; }
            = new List<ScheduleBreak>();
    }
}
