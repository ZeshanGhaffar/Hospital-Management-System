using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("LabOrderDetails")]
public class LabOrderDetail
{
    public int Id { get; set; }
    public int LabOrderId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public string? TestCode { get; set; }
    public string? ResultValue { get; set; }
    public string? ReferenceRange { get; set; }
    public string? Unit { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Completed
    public int? PerformedBy { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual LabOrder? LabOrder { get; set; }
}