//using Hospital.Shared.Models;
using HospMSmvc.ViewModels;

namespace HospMSmvc.DTO
{
    public class DoctorNearestSlotVM
    {
        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        public string Specialization { get; set; }

        public ScheduleDetailVM? NearestSlot { get; set; }

        public bool IsAvailableToday { get; set; }
    }
}
