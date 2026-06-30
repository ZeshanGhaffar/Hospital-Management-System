using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.Models
{
    public class SlotLock
    {
        public int Id { get; set; }

        public int ScheduleDetailId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }

        public DateTime LockedAt { get; set; }
        public DateTime ExpiresAt { get; set; }

        public bool IsConfirmed { get; set; }
    }
}
