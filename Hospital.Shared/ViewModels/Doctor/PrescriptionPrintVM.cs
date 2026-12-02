using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class PrescriptionPrintVM
{
    // Prescription
    public int PrescriptionId { get; set; }
    //public string TokenNumber { get; set; } = string.Empty;
    public string PrescriptionNumber => $"RX-{PrescriptionId}";
    public DateTime PrescriptionDate { get; set; }


    // Patient
    public int PatientId { get; set; }

    public string PatientName { get; set; } = "";

    public string? MRN { get; set; }

    public string? CNIC { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? PhoneNo { get; set; }

    public string? Address { get; set; }

    // Visit

    public int VisitId { get; set; }

    public string VisitNumber => $"VIS-{VisitId}";


    public string TokenNumber { get; set; } = "";

    public DateTime VisitDate { get; set; }

    // Doctor

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = "";

    public string? PMDCNo { get; set; }

    public string? Qualification { get; set; }

    public string? Department { get; set; }

    public string? RoomNo { get; set; }

    public string? Shift { get; set; }

    public string? Specialization { get; set; }

    public string? SignaturePath { get; set; }

    public string? StampPath { get; set; }


    // Nurse


    public string? NurseName { get; set; }


    // Vitals


    public decimal? Temperature { get; set; }

    public decimal? SugarLevel { get; set; }

    public decimal? SystolicBP { get; set; }

    public decimal? DiastolicBP { get; set; }

    public decimal? Pulse { get; set; }

    public int? Respiratory { get; set; }

    public decimal? Weight { get; set; }

    public decimal? SpecificVitals { get; set; }

    public string? OtherVitals { get; set; }


    // Symptoms
    public string? Symptoms { get; set; }

    // Diagnosis
    public string? DiagnosisReason { get; set; }

    public string? DiagnosisType { get; set; }

    public string? Severity { get; set; }

    public string? DiagnosisDetails { get; set; }


    // Medicines
    public List<MedicinePrintVM> Medicines { get; set; } = new();


    // Investigations

    public List<InvestigationPrintVM> Investigations { get; set; } = new();

    // Advice

    public List<AdvicePrintVM> Advice { get; set; } = new();

    // Follow Up

    public FollowUpPrintVM? FollowUp { get; set; }


    // Footer


    public DateTime PrintedOn { get; set; } = DateTime.Now;


    public string PrintedBy { get; set; } = "";

    public string FooterMessage { get; set; } = "This prescription is confidential and intended only for the patient.";
}
