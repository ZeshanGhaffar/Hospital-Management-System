using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Shared.Models;

[Table("PharmacyDispenseItem", Schema = "dbo")]
public class PharmacyDispenseItem
{
    [Key]
    public int Id { get; set; }

    public int PharmacyDispenseId { get; set; }

    public int PharmacyInventoryId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalPrice { get; set; }

    public bool IsDeleted { get; set; } = false;

    [ForeignKey("PharmacyDispenseId")]
    public virtual PharmacyDispense? PharmacyDispense { get; set; }

    [ForeignKey("PharmacyInventoryId")]
    public virtual PharmacyInventory? PharmacyInventory { get; set; }
}