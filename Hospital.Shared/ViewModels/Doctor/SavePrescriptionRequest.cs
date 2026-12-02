using Hospital.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class SavePrescriptionRequest
{
    public int AppointmentId { get; set; }
    public int VisitId { get; set; }
    public int DoctorId { get; set; }
    public int VitalId { get; set; }
    public bool IsFinalSign { get; set; }


    public List<MedicineVM> Medicines { get; set; } = new();
    public List<InvestigationPrintVM> Investigations { get; set; } = new();

    public List<AdvicePrintVM> Advice { get; set; } = new();

    public FollowUpPrintVM? FollowUp { get; set; }
}

public class MedicineVM
{
    public string? MedicineName { get; set; }

    public string? GenericName { get; set; }

    public string? Strength { get; set; }

    public string? DosageForm { get; set; }

    public string? Route { get; set; }

    public string? Frequency { get; set; }

    public string? Duration { get; set; }

    public int Quantity { get; set; }

    public string? MedType { get; set; }

    public string? Instructions { get; set; }
}
