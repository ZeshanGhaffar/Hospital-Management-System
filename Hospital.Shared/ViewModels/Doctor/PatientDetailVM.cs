using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class PatientDetailVM
{
    // Appointment Info
    public int AppointmentId { get; set; }
    public string TokenNumber { get; set; } = string.Empty;
    public string SlotTime { get; set; } = string.Empty;

    // Patient Info
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? MRN { get; set; }
    public int? Age { get; set; }
    public string? Gender { get; set; }
    public string? Phone { get; set; }

    // Vitals
    public decimal? Temperature { get; set; }
    public decimal? Pulse { get; set; }
    public decimal? SystolicBP { get; set; }
    public decimal? DiastolicBP { get; set; }
    public int? Respiratory { get; set; }
    public decimal? SugarLevel { get; set; }
    public decimal? Weight { get; set; }
    public string? OtherDetails { get; set; }

    // Visit
    public int? VisitId { get; set; }
    public string? Symptoms { get; set; }

    // Vitals Id
    public int? VitalId { get; set; }
    public int DoctorId { get; set; }
}
