using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("BloodIssueRequest")]
public class BloodIssueRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }

    public int? RequestedByDoctorId { get; set; }

    [Required, StringLength(10)]
    public string RequiredBloodGroup { get; set; } = "O+";

    [Required, StringLength(40)]
    public string ComponentType { get; set; } = "Whole Blood";

    public int UnitsRequired { get; set; } = 1;

    [Required, StringLength(20)]
    public string Priority { get; set; } = "Routine"; // Routine, Urgent, Emergency

    [Required, StringLength(30)]
    public string CrossMatchStatus { get; set; } = "Pending"; // Pending, Compatible, Issued

    public int? AssignedBagId { get; set; }
    public DateTime? IssuedAt { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }

    [ValidateNever]
    public virtual Patient? Patient { get; set; }

    [ValidateNever]
    public virtual Doctor? RequestedByDoctor { get; set; }

    [ValidateNever]
    public virtual BloodBagInventory? AssignedBag { get; set; }
}