using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class Visit
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public DateTime VisitDate { get; set; }

    [StringLength(500)]
    public string? Symptoms { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation
    public Patient? Patient { get; set; }
    public Vitals? Vitals { get; set; }
}
