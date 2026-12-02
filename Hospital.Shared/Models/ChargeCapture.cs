using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("ChargeCapture")]
public class ChargeCapture
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int? AppointmentId { get; set; }
    public int? VisitId { get; set; }
    public int? DoctorId { get; set; }
    public int? PrescriptionId { get; set; }
    public string? ServiceName { get; set; }
    public ChargeCaptureStatus Status { get; set; } = ChargeCaptureStatus.PendingBilling;
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int CreatedBy { get; set; }


    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }

    // Navigation Property
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public List<ChargeCaptureItem> Items { get; set; } = new();
}


public enum ChargeCaptureStatus
{
    PendingBilling = 1,
    Billed = 2,
    Cancelled = 3
}
