using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("PurchaseOrderItem")]
public class PurchaseOrderItem
{
    [Key] public int Id { get; set; }
    [Required] public int PurchaseOrderId { get; set; }
    [Required] public int InventoryItemId { get; set; }
    [Required] public int QuantityOrdered { get; set; }
    public int QuantityReceived { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal UnitPrice { get; set; }

    public virtual PurchaseOrder? PurchaseOrder { get; set; }
    public virtual InventoryItem? InventoryItem { get; set; }
}