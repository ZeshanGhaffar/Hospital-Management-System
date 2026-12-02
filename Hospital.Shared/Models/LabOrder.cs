using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("LabOrders")]
public class LabOrder
{
    public int Id { get; set; }
    public int PrescriptionId { get; set; }
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public int? VisitId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string OrderStatus { get; set; } = "Pending"; // Pending, SampleCollected, InProcess, Completed, Cancelled
    public string? SampleType { get; set; }
    public DateTime? SampleCollectedAt { get; set; }
    public int? SampleCollectedBy { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid, Paid
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation Property
    public virtual ICollection<LabOrderDetail> Details { get; set; } = new List<LabOrderDetail>();
}