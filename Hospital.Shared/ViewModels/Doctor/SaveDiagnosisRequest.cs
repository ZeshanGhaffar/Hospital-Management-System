using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Doctor;

public class SaveDiagnosisRequest
{
    public int AppointmentId { get; set; }
    public string? Reason { get; set; }
    public string? DiagnosisType { get; set; }
    public string? Severity { get; set; }
    public string? Details { get; set; }
}
