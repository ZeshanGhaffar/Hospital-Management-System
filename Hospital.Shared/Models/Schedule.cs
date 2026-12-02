using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.Models;

public class Schedule
{
    public int Id { get; set; }

    public int DoctorId { get; set; }
    public int? DayOfWeek { get; set; }
    public int ScheduleType { get; set; }

    public string Name { get; set; }

    public bool IsActive { get; set; }
    public bool? IsAvailable { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation

    public virtual Doctor Doctor { get; set; }

    public ICollection<ScheduleDetail> ScheduleDetails { get; set; } = new List<ScheduleDetail>();
}
