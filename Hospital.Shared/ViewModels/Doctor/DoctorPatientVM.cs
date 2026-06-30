using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor
{
    public class DoctorPatientVM
    {
        public int AppointmentId { get; set; }
        public string TokenNumber { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientMRN { get; set; } = string.Empty;
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string SlotTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool VitalsEntered { get; set; }
        public bool PrescriptionDone { get; set; }
    }
}
