using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class PatientHistoryVM
{
    public int PrescriptionId { get; set; }
    public DateTime VisitDate { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string? ChiefComplaint { get; set; }
    public string? Diagnosis { get; set; }
    public List<MedicineHistoryVM> Medicines { get; set; } = new List<MedicineHistoryVM>();
}