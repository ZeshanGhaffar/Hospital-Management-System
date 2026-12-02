using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("FollowUp")]
public class FollowUp
{
    [Key]
    public int Id { get; set; }

    public int PrescriptionId { get; set; }

    public DateTime? FollowUpDate { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    public bool IsActive { get; set; }


    [StringLength(200)]
    public string? Reason { get; set; }             

    [StringLength(200)]
    public string? MedicationAdvice { get; set; }   

    [StringLength(500)]
    public string? ActionItems { get; set; }         

    [ForeignKey(nameof(PrescriptionId))]
    public virtual Prescription? Prescription { get; set; }
}