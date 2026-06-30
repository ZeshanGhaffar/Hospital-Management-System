using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor
{
    public class SavePrescriptionRequest
    {
        public int AppointmentId { get; set; }
        public int VisitId { get; set; }
        public int DoctorId { get; set; }
        public int VitalId { get; set; }
        public List<MedicineVM> Medicines { get; set; } = new();
    }

    public class MedicineVM
    {
        public string? MedType { get; set; }
        public string? MedicineName { get; set; }
        public string? Instructions { get; set; }
    }
}
