using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("InventoryBatch")]
public class InventoryBatch
{
    [Key] public int Id { get; set; }
    [Required] public int InventoryItemId { get; set; }
    [Required][StringLength(50)] public string BatchNumber { get; set; } = string.Empty;
    public DateTime? ManufactureDate { get; set; }
    [Required] public DateTime ExpiryDate { get; set; }
    [Required] public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal UnitCost { get; set; }

    public virtual InventoryItem? InventoryItem { get; set; }
}