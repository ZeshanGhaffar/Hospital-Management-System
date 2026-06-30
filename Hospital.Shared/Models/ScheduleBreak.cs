using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.Models;

public class ScheduleBreak
{
    public int Id { get; set; }

    public int ScheduleDetailId { get; set; }

    public string Name { get; set; }

    public DateTime BreakStartTime { get; set; }

    public DateTime BreakEndTime { get; set; }

    public virtual ScheduleDetail ScheduleDetail { get; set; }
}
