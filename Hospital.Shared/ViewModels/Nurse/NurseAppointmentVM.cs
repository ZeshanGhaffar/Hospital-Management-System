using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Nurse
{
    public class NurseAppointmentVM
    {
        public int AppointmentId { get; set; }
        public string TokenNumber { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientMRN { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string SlotTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool VitalsEntered { get; set; }  // ✅ Vitals entered hai ya nahi
    }
}
