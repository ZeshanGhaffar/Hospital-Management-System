using Hospital.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class VitalsEntryDto
{
    public int TokenId { get; set; }
    public decimal? BloodPressureSystolic { get; set; }
    public decimal? BloodPressureDiastolic { get; set; }
    public decimal? PulseRate { get; set; }
    public decimal? Temperature { get; set; }
    public decimal? Weight { get; set; }
    public decimal? SpO2 { get; set; }
    public string? NurseNotes { get; set; }
}

public class QueueTokenDisplayDto
{
    public int TokenId { get; set; }
    public int TokenNumber { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string RoomNo { get; set; } = string.Empty;
    public QueueStatus Status { get; set; }
    public DateTime TokenDate { get; set; }
}
