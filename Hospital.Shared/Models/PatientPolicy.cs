using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("PatientPolicy")]
public class PatientPolicy
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int PanelId { get; set; }

    [Required, StringLength(60)]
    public string PolicyNumber { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string CardNumber { get; set; } = string.Empty;

    [StringLength(60)]
    public string? EmployeeOrMemberId { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal CoveragePercent { get; set; } = 80m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AvailableLimit { get; set; } = 500000m;

    public DateTime ValidFrom { get; set; } = DateTime.Today;
    public DateTime ValidTo { get; set; } = DateTime.Today.AddYears(1);

    [Required, StringLength(30)]
    public string VerificationStatus { get; set; } = "Pending"; // Verified, Pending, Expired, Rejected

    public DateTime? VerifiedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }

    [ValidateNever]
    public virtual Patient? Patient { get; set; }

    [ValidateNever]
    public virtual InsurancePanel? Panel { get; set; }
}