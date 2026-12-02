using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("InsuranceClaim")]
public class InsuranceClaim
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string ClaimNumber { get; set; } = string.Empty;

    [Required]
    public int PatientPolicyId { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int PanelId { get; set; }

    [Required, StringLength(50)]
    public string TreatmentType { get; set; } = "IPD"; // OPD, IPD, Emergency, Surgery, Diagnostics

    [Required, StringLength(500)]
    public string DiagnosisOrProcedure { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedOrBilledAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ApprovedAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PatientCopayAmount { get; set; }

    [Required, StringLength(30)]
    public string Stage { get; set; } = "PreAuthRequested"; // PreAuthRequested, PreAuthApproved, Settled, Rejected

    [StringLength(500)]
    public string? PanelRemarks { get; set; }

    public DateTime? ActionedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }

    [ValidateNever]
    public virtual PatientPolicy? PatientPolicy { get; set; }

    [ValidateNever]
    public virtual Patient? Patient { get; set; }

    [ValidateNever]
    public virtual InsurancePanel? Panel { get; set; }
}