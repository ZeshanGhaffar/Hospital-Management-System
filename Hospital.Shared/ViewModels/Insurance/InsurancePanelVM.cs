using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Insurance;

public class InsurancePanelVM
{
    public int Id { get; set; }
    public string PanelCode { get; set; } = string.Empty;
    public string PanelName { get; set; } = string.Empty;
    public string PanelType { get; set; } = "Insurance";
    public string? ContactPerson { get; set; }
    public string? PhoneNo { get; set; }
    public string? Email { get; set; }
    public decimal DefaultCoveragePercent { get; set; } = 80m;
    public decimal MaxClaimLimit { get; set; } = 500000m;
    public bool IsActive { get; set; } = true;
}

public class PatientPolicyVM
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? MRN { get; set; }
    public int PanelId { get; set; }
    public string? PanelName { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public string? EmployeeOrMemberId { get; set; }
    public decimal CoveragePercent { get; set; } = 80m;
    public decimal AvailableLimit { get; set; } = 500000m;
    public DateTime ValidFrom { get; set; } = DateTime.Today;
    public DateTime ValidTo { get; set; } = DateTime.Today.AddYears(1);
    public string VerificationStatus { get; set; } = "Pending";
    public DateTime? VerifiedAt { get; set; }

    public IEnumerable<SelectListItem>? PatientsList { get; set; }
    public IEnumerable<SelectListItem>? PanelsList { get; set; }
}

public class InsuranceClaimVM
{
    public int Id { get; set; }
    public string ClaimNumber { get; set; } = string.Empty;
    public int PatientPolicyId { get; set; }
    public string? PolicyNumber { get; set; }
    public string? CardNumber { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? MRN { get; set; }
    public int PanelId { get; set; }
    public string? PanelName { get; set; }
    public string TreatmentType { get; set; } = "IPD";
    public string DiagnosisOrProcedure { get; set; } = string.Empty;
    public decimal EstimatedOrBilledAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal PatientCopayAmount { get; set; }
    public string Stage { get; set; } = "PreAuthRequested";
    public string? PanelRemarks { get; set; }
    public DateTime CreatedAt { get; set; }

    public IEnumerable<SelectListItem>? VerifiedPoliciesList { get; set; }
}

public class InsuranceDashboardVM
{
    public int TotalPanels { get; set; }
    public int VerifiedPoliciesCount { get; set; }
    public int PendingPreAuthCount { get; set; }
    public decimal TotalApprovedAmount { get; set; }

    public List<InsurancePanelVM> Panels { get; set; } = new();
    public List<PatientPolicyVM> Policies { get; set; } = new();
    public List<InsuranceClaimVM> Claims { get; set; } = new();
}