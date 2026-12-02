using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class ChargeCaptureDTO
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string MRN { get; set; } = string.Empty;
    public int? AppointmentId { get; set; }
    public int? DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ItemsCount { get; set; }

    //new
    public int? InsuranceClaimId { get; set; }
    public string? InsuranceClaimNumber { get; set; }
    public string? InsurancePanelName { get; set; }
    public decimal InsuranceApprovedAmount { get; set; }
    public decimal NetPatientPayableAmount { get; set; }

    public List<ChargeCaptureItemDTO> Items { get; set; } = new();
}

public class ChargeCaptureItemDTO
{
    public int Id { get; set; }
    public string ItemType { get; set; } = string.Empty;
    public int? ServiceOrInvestigationId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}