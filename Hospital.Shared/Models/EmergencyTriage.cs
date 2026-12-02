using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Hospital.Shared.Models;

[Table("EmergencyTriage")]
public class EmergencyTriage
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int PatientId { get; set; }
    [Required, StringLength(50)]
    public string ArrivalMode { get; set; } = "Walk-in"; // Ambulance, Walk-in, etc.
    [Required]
    public int EsiLevel { get; set; } = 3; // 1 to 5 ESI triage scale
    [Required]
    public string ChiefComplaint { get; set; } = string.Empty;
    public int? HeartRate { get; set; }
    [StringLength(20)]
    public string? BloodPressure { get; set; }
    public decimal? Temperature { get; set; }
    public int? OxygenSaturation { get; set; }
    [Required, StringLength(50)]
    public string ErBedNumber { get; set; } = string.Empty;
    public int? AttendingDoctorId { get; set; }
    [StringLength(50)]
    public string Status { get; set; } = "Triaged"; // Triaged, Under Treatment, Stabilized, Discharged
    [StringLength(100)]
    public string? Outcome { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }

    [ValidateNever]
    public virtual Patient? Patient { get; set; }
    [ValidateNever]
    public virtual Doctor? AttendingDoctor { get; set; }
}