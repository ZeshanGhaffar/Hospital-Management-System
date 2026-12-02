using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("StaffAttendances")]
public class StaffAttendance
{
    [Key]
    public int Id { get; set; }
    public int StaffId { get; set; }
    public DateTime AttendanceDate { get; set; } = DateTime.Today;
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public string Status { get; set; } = "Present"; // Present, Absent, Late, HalfDay
}