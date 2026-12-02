using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("DutyRosters")]
public class DutyRoster
{
    [Key]
    public int Id { get; set; }
    public int StaffId { get; set; } // Staff ya Doctor ID
    public string ShiftName { get; set; } = "Morning"; // Morning, Evening, Night
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public DateTime DutyDate { get; set; }
    public bool IsActive { get; set; } = true;
}