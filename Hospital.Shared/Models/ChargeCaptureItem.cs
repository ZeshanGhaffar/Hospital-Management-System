using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("ChargeCaptureItem")]
public class ChargeCaptureItem
{
    public int Id { get; set; }
    public int ChargeCaptureId { get; set; }

    public string ItemType { get; set; } = string.Empty; // "Consultation", "Investigation", "Procedure"
    public int? ServiceOrInvestigationId { get; set; }
    public string ItemName { get; set; } = string.Empty;

    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

    public ChargeCapture ChargeCapture { get; set; } = null!;
}
