using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hospital.Shared.Models;

public class Shift
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string ShiftName { get; set; } = string.Empty;   // Morning, Evening, Night

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}