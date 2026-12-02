using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("IPDAdmission")]
public class IPDAdmission
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Required]
    [StringLength(50)]
    public string BedNumber { get; set; } = string.Empty;

    public DateTime AdmissionDate { get; set; } = DateTime.Now;
    public DateTime? DischargeDate { get; set; }

    [Required]
    public int AdmittingDoctorId { get; set; }

    [Required]
    public string InitialDiagnosis { get; set; } = string.Empty;

    public string? DischargeSummary { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = "Admitted"; // Admitted / Discharged
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public virtual Patient? Patient { get; set; }
    public virtual Room? Room { get; set; }
}