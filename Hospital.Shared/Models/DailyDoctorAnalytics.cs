using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("DailyDoctorAnalytics")]
public class DailyDoctorAnalytics
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public DateTime ReportDate { get; set; }
    public int TotalPatients { get; set; }
    public decimal TotalRevenue { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual Doctor? Doctor { get; set; }
}