using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class SaveConsultationDTO
{
    public int AppointmentId { get; set; }
    public int VisitId { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int VitalId { get; set; }
    public bool IsFinalSign { get; set; } // False = Draft, True = Sign & Complete

    public List<MedicineDTO> Medicines { get; set; } = new();
    public List<InvestigationDTO> Investigations { get; set; } = new();
    public List<AdviceDTO> Advice { get; set; } = new();
    public FollowUpDTO? FollowUp { get; set; }
}

public class MedicineDTO
{
    public string MedType { get; set; } = string.Empty;
    public string MedicineName { get; set; } = string.Empty;
    public string GenericName { get; set; } = string.Empty;
    public string Strength { get; set; } = string.Empty;
    public string DosageForm { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
}

public class InvestigationDTO
{
    public string InvestigationName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public decimal? Price { get; set; }
}

public class AdviceDTO
{
    public string AdviceText { get; set; } = string.Empty;
}

public class FollowUpDTO
{
    public DateTime? FollowUpDate { get; set; }
    public string FollowUpReason { get; set; } = string.Empty;
    public string FollowUpMedicationAdvice { get; set; } = string.Empty;
    public string FollowUpActionItems { get; set; } = string.Empty;
    public string FollowUpNotes { get; set; } = string.Empty;
}
