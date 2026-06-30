using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class Role
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string RoleName { get; set; } = string.Empty;   // Admin, Doctor, Nurse, Receptionist

    [StringLength(200)]
    public string? Description { get; set; }
}