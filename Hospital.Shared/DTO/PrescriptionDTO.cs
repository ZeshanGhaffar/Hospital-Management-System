using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class PrescriptionDTO
{
    public int? PatientId { get; set; }
    public int DoctorId { get; set; }
    public int? AppointmentId { get; set; }
    public int VisitId { get; set; }
    public int? VitalId { get; set; }
    public bool IsDraft { get; set; } = true;
    public string? Status { get; set; } = "Draft";
    public int UserId { get; set; }

    public List<PrescriptionDetailDTO> Medicines { get; set; } = new();

    // Fixes 'PrescriptionDTO does not contain a definition for Investigations'
    public List<InvestigationDTO> Investigations { get; set; } = new();
}

public class PrescriptionDetailDTO
{
    public string? MedType { get; set; }
    public string? MedicineName { get; set; }
    public string? GenericName { get; set; }
    public string? Strength { get; set; }
    public string? DosageForm { get; set; }
    public string? Route { get; set; }
    public string? Frequency { get; set; }
    public string? Duration { get; set; }
    public string? Instructions { get; set; }
}

