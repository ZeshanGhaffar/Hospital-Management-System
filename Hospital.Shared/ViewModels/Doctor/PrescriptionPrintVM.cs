using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class PrescriptionPrintVM
{
    public int PrescriptionId { get; set; }
    public string TokenNumber { get; set; } = string.Empty;
    public string? MRN { get; set; }

    public string? PMDCNo { get; set; }

    public string PatientName { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? Gender { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? Symptoms { get; set; }
    public DateTime Date { get; set; }


    public string? DiagnosisReason { get; set; }
    public string? DiagnosisType { get; set; }
    public string? Severity { get; set; }
    public string? DiagnosisDetails { get; set; }

    public List<MedicineVM> Medicines { get; set; } = new();
}
