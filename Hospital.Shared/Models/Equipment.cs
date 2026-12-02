using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("Equipment")]
public class Equipment
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string EquipmentName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string SerialNumber { get; set; } = string.Empty;

    [Required]
    public int DepartmentId { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Operational";

    [DataType(DataType.Date)]
    public DateTime? PurchaseDate { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation Property
    public virtual Department? Department { get; set; }
}