using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class SyncModuleChargeDTO
{
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public string SourceModule { get; set; } = string.Empty; // "Emergency", "BloodBank", "OT", "IPD"
    public string Category { get; set; } = "Procedure";     // "Emergency", "BloodBank", "Surgery", "IPD"
    public string ItemDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1m;
    public decimal UnitPrice { get; set; }
}

public class InsuranceSettlementSyncDTO
{
    public int ChargeCaptureId { get; set; }
    public int PatientId { get; set; }
    public int? InsuranceClaimId { get; set; }
    public string? ClaimNumber { get; set; }
    public string? PanelName { get; set; }
    public decimal ApprovedAmount { get; set; }
}
public class InsuranceClaimSummaryDTO
{
    public int ClaimId { get; set; }
    public string ClaimNumber { get; set; } = string.Empty;
    public string PanelName { get; set; } = string.Empty;
    public string Stage { get; set; } = string.Empty;
    public decimal EstimatedOrBilledAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal PatientCopayAmount { get; set; }
}