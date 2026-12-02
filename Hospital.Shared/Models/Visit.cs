using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace Hospital.Shared.Models;

public class Visit
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public int? ChargeCaptureId { get; set; }

    [Required]
    public DateTime VisitDate { get; set; } = DateTime.Now;

    [StringLength(200)] // Database DB schema ke mutabiq 200 mark karein
    public string? Symptoms { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Active";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ValidateNever]
    public virtual Patient? Patient { get; set; }

    [ValidateNever]
    public virtual ChargeCapture? ChargeCapture { get; set; }

    [ValidateNever]
    public virtual Vitals? Vitals { get; set; }
}
