using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("InventoryItem")]
public class InventoryItem
{
    [Key] public int Id { get; set; }
    [Required][StringLength(150)] public string ItemName { get; set; } = string.Empty;
    [Required][StringLength(50)] public string Category { get; set; } = "Pharmacy"; // Pharmacy, Laboratory
    [Required][StringLength(50)] public string Unit { get; set; } = "Box";
    public int MinimumStockLevel { get; set; } = 10;
    public int CurrentStock { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    public virtual ICollection<InventoryBatch> Batches { get; set; } = new List<InventoryBatch>();
}