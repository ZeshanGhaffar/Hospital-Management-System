using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class PrescriptionDetail
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PrescriptionId { get; set; }

    [StringLength(50)]
    public string? MedType { get; set; }      // Tablet, Syrup, Injection

    [StringLength(100)]
    public string? MedicineName { get; set; }

    [StringLength(500)]
    public string? Instructions { get; set; }  // 1 tab 3 times daily

    public int CreatedBy { get; set; }
    public int UpdatedBy { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }



    public string? GenericName { get; set; }

    public string? Strength { get; set; }

    public string? DosageForm { get; set; }

    public string? Route { get; set; }

    public string? Frequency { get; set; }

    public string? Duration { get; set; }

    // Navigation
    public Prescription? Prescription { get; set; }
}
