using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels
{
    public class LockSlotVM
    {
        public int ScheduleDetailId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
    }
}
