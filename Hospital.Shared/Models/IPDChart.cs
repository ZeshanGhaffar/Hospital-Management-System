using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("IPDChart")]
public class IPDChart
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IPDAdmissionId { get; set; }

    public DateTime RecordedDate { get; set; } = DateTime.Now;

    [StringLength(50)]
    public string? Temperature { get; set; }

    [StringLength(50)]
    public string? BloodPressure { get; set; }

    [StringLength(50)]
    public string? PulseRate { get; set; }

    public string? NursingNotes { get; set; }
    public string? MedicationAdminRecord { get; set; }
    public string? DoctorRoundNotes { get; set; }

    // Navigation Property
    public virtual IPDAdmission? IPDAdmission { get; set; }
}