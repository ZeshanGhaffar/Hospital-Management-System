using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Shared.Models;

[Table("PharmacyDispense", Schema = "dbo")]
public class PharmacyDispense
{
    [Key]
    public int Id { get; set; }

    public int PrescriptionId { get; set; }

    public int PatientId { get; set; }

    public int VisitId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Dispensed";

    public int DispensedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; } = false;

    public virtual ICollection<PharmacyDispenseItem> Items { get; set; } = new List<PharmacyDispenseItem>();
}