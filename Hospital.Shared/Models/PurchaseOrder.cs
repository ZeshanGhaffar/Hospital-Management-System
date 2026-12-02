using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("PurchaseOrder")]
public class PurchaseOrder
{
    [Key] public int Id { get; set; }
    [Required] public int SupplierId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public DateTime? ExpectedDeliveryDate { get; set; }
    [StringLength(50)] public string Status { get; set; } = "Pending"; // Pending, Received, Cancelled
    [Column(TypeName = "decimal(18,2)")] public decimal TotalAmount { get; set; }

    public virtual Supplier? Supplier { get; set; }
    public virtual ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
}