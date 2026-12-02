using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("SurgeryBooking")]
public class SurgeryBooking
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int PatientId { get; set; }
    [Required]
    public int DoctorId { get; set; } // Surgeon
    public int? AnesthetistId { get; set; }
    [Required, StringLength(100)]
    public string OperationTheaterName { get; set; } = string.Empty;
    [Required, StringLength(200)]
    public string SurgeryName { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    [StringLength(50)]
    public string Priority { get; set; } = "Elective"; // Elective, Emergency
    [StringLength(50)]
    public string Status { get; set; } = "Scheduled"; // Scheduled, In-Progress, Completed, Cancelled
    public string? PreOpNotes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }

    [ValidateNever]
    public virtual Patient? Patient { get; set; }
    [ValidateNever]
    public virtual Doctor? Doctor { get; set; }
    [ValidateNever]
    public virtual TheatreLog? TheatreLog { get; set; }
}