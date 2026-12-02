using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.Models;

public enum QueueStatus
{
    Waiting = 1,
    InConsultation = 2,
    Completed = 3,
    NoShow = 4,
    Cancelled = 5
}

public class QueueToken
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public int TokenNumber { get; set; }
    public DateTime TokenDate { get; set; } = DateTime.Today;
    public QueueStatus Status { get; set; } = QueueStatus.Waiting;

    // Vitals
    public decimal? BloodPressureSystolic { get; set; }
    public decimal? BloodPressureDiastolic { get; set; }
    public decimal? PulseRate { get; set; }
    public decimal? Temperature { get; set; }
    public decimal? Weight { get; set; }
    public decimal? SpO2 { get; set; }
    public string? NurseNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CalledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
