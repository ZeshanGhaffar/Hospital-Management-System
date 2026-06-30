using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Text;

namespace Hospital.Shared.Models;

public class Appointment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }
    public int ScheduleDetailId { get; set; }


    public DateTime SlotStartTime { get; set; }
    public DateTime SlotEndTime { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime AppointmentDate { get; set; }

    [Required]
    [StringLength(20)]
    public string? Status { get; set; }

    [Required]
    [StringLength(20)]
    public string? TokenNumber { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime UpdatedAt { get; set; }

    [Required]
    public int CreatedBy { get; set; }

    [Required]
    public int UpdatedBy { get; set; }

    [Required]
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties (optional, if you want EF relationships)
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public virtual ScheduleDetail? ScheduleDetail { get; set; }
}
