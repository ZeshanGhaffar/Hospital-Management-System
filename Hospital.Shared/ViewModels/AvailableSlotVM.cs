using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels
{
    public class AvailableSlotVM
    {
        public int ScheduleDetailId { get; set; }

        public DateTime SlotStart { get; set; }

        public DateTime SlotEnd { get; set; }

        public DateTime SlotDate { get; set; }

        public string DisplayDate { get; set; }
        public string DisplayStartTime { get; set; }

        public string DisplayEndTime { get; set; }
        public string DisplaySlot => $"{SlotStart:hh:mm tt} - {SlotEnd:hh:mm tt}";

    }
}
