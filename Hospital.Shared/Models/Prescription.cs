
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Shared.Models;

public class Prescription
{
    [Key]
    public int Id { get; set; }

    public int? PatientId { get; set; }

    [Required]
    public int VisitId { get; set; }

    [Required]
    public int AppointmentId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    public int? VitalId { get; set; } // Nullable if optional


    public bool IsDraft { get; set; } = true;
    public string Status { get; set; } = "Draft";
    public DateTime? SignedAt { get; set; }


    public int CreatedBy { get; set; }
    public int UpdatedBy { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }


    [StringLength(200)]
    public string? FollowUpReason { get; set; }

    [StringLength(200)]
    public string? FollowUpMedicationAdvice { get; set; }

    [StringLength(500)]
    public string? FollowUpActionItems { get; set; }

    public string? FollowUpNotes { get; set; }

    //  Foreign Key Mappings (EF Core Shadow Columns rokne ke liye)


    [ForeignKey(nameof(PatientId))]
    public virtual Patient? Patient { get; set; }

    [ForeignKey(nameof(DoctorId))]
    public virtual Doctor? Doctor { get; set; }

    [ForeignKey(nameof(VisitId))]
    public virtual Visit? Visit { get; set; }

    [ForeignKey(nameof(AppointmentId))]
    public virtual Appointment? Appointment { get; set; }

    [ForeignKey(nameof(VitalId))]
    public virtual Vitals? Vitals { get; set; }

    public virtual ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
    public virtual ICollection<Investigation> Investigations { get; set; } = new List<Investigation>();
    public virtual ICollection<Advice> Advices { get; set; } = new List<Advice>();
    public virtual ICollection<FollowUp> FollowUps { get; set; } = new List<FollowUp>();
}