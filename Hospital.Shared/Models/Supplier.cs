using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("Supplier")]
public class Supplier
{
    [Key] public int Id { get; set; }
    [Required][StringLength(150)] public string SupplierName { get; set; } = string.Empty;
    [StringLength(100)] public string? ContactPerson { get; set; }
    [StringLength(50)] public string? Phone { get; set; }
    [StringLength(100)] public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}