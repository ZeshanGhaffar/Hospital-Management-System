using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Shared.Models;

[Table("PharmacyInventory", Schema = "dbo")]
public class PharmacyInventory
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string MedicineName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? GenericName { get; set; }

    public string? Manufacturer { get; set; }
    public string? Category { get; set; }

    [Required]
    [StringLength(50)]
    public string BatchNumber { get; set; } = string.Empty;

    public int StockQuantity { get; set; }

    public decimal PurchasePrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    public DateTime ExpiryDate { get; set; }


    public string? RackLocation { get; set; }
    public int ReorderLevel { get; set; } = 10;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }
}