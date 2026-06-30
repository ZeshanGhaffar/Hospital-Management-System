using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class Diagnosis
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AppointmentId { get; set; }

    [StringLength(200)]
    public string? Reason { get; set; }          // e.g. "Fever and headache"

    [StringLength(100)]
    public string? DiagnosisType { get; set; }   // e.g. "Viral Infection"

    [StringLength(20)]
    public string? Severity { get; set; }        // Mild, Moderate, Severe

    [StringLength(500)]
    public string? Details { get; set; }         // Doctor ka detailed note

    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
    public int CreatedBy { get; set; }
    public int UpdatedBy { get; set; }
    public bool IsActive { get; set; }

    // Navigation
    public Appointment? Appointment { get; set; }
}