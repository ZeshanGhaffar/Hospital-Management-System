using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Patient;

public class PatientPortalDashboardVM
{
    // Patient Profile Info
    public int PatientId { get; set; }
    public string PatientName { get; set; } = "";
    public string? MRN { get; set; }
    public string? PhoneNo { get; set; }
    public string? Gender { get; set; }
    public int? Age { get; set; }

    // Summary Counts for Portal Cards
    public int TotalPrescriptions { get; set; }
    public int TotalLabReports { get; set; }
    public int UnpaidInvoicesCount { get; set; }

    // Recent Lists for Dashboard Quick View
    public List<PrescriptionPrintVM> RecentPrescriptions { get; set; } = new();
    public List<LabOrder> RecentLabReports { get; set; } = new();
    public List<ChargeCapture> RecentInvoices { get; set; } = new();
}