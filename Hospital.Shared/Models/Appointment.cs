using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;
using System.Text;

namespace Hospital.Shared.Models;

[Table("Appointment")]
public class Appointment
{
    [Key]
    [Column(Order = 1)]
    public int Id { get; set; }

    [Required]
    [Column(Order = 2)]
    public int PatientId { get; set; }

    [Required]
    [Column(Order = 3)]
    public int DoctorId { get; set; }

    [Required]
    [Column(Order = 4)]
    public int ScheduleDetailId { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [Column(Order = 5)]
    public DateTime AppointmentDate { get; set; }

    [Required]
    [StringLength(20)]
    [Column(Order = 6)]
    public string? Status { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [Column(Order = 7)]
    public DateTime CreatedAt { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [Column(Order = 8)]
    public DateTime UpdatedAt { get; set; }

    [Required]
    [Column(Order = 9)]
    public int CreatedBy { get; set; }

    [Required]
    [Column(Order = 10)]
    public int UpdatedBy { get; set; }

    [Required]
    [Column(Order = 11)]
    public bool IsActive { get; set; } = true;

    [Required]
    [StringLength(50)]
    [Column(Order = 12)]
    public string TokenNumber { get; set; } = string.Empty;

    [Required]
    [Column(Order = 13)]
    public DateTime SlotStartTime { get; set; }

    [Required]
    [Column(Order = 14)]
    public DateTime SlotEndTime { get; set; }

    [Required]
    [Column(Order = 15)]
    public bool IsDeleted { get; set; } = false;

    // Navigation Properties
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public virtual ScheduleDetail? ScheduleDetail { get; set; }
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public virtual ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();

}