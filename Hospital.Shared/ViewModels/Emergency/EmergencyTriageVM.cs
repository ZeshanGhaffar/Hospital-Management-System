using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital.Shared.ViewModels.Emergency;

public class EmergencyTriageVM
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? MRN { get; set; }
    public string ArrivalMode { get; set; } = "Walk-in";
    public int EsiLevel { get; set; } = 3;
    public string ChiefComplaint { get; set; } = string.Empty;
    public int? HeartRate { get; set; }
    public string? BloodPressure { get; set; }
    public decimal? Temperature { get; set; }
    public int? OxygenSaturation { get; set; }
    public string ErBedNumber { get; set; } = string.Empty;
    public int? AttendingDoctorId { get; set; }
    public string? DoctorName { get; set; }
    public string Status { get; set; } = "Triaged";
    public string? Outcome { get; set; }
    public DateTime CreatedAt { get; set; }

    // Dropdown SelectLists for UI
    public IEnumerable<SelectListItem>? PatientsList { get; set; }
    public IEnumerable<SelectListItem>? DoctorsList { get; set; }
}