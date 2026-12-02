using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models;

[Table("PatientWaitTimeLogs")]
public class PatientWaitTimeLog
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime ArrivalTime { get; set; }
    public DateTime? ConsultationStartTime { get; set; }
    public DateTime? ConsultationEndTime { get; set; }
    public int? WaitTimeMinutes { get; set; }
    public int? TotalVisitMinutes { get; set; }
    public string? SlotName { get; set; }
    public DateTime LogDate { get; set; }
}