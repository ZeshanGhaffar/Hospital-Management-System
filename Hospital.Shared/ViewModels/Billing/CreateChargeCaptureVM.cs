using Hospital.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Billing;

public class CreateChargeCaptureViewModel
{
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public int? VisitId { get; set; }

    // Header Enterprise Fields
    public string EncounterType { get; set; } = "OPD"; // OPD, IPD, ER
    public string PaymentCategory { get; set; } = "SelfPay"; // SelfPay, Panel, SehatCard
    public string? PanelName { get; set; }
    public string? WardBedNo { get; set; }

    // Financials
    public decimal SubTotal { get; set; }
    public decimal TotalDiscount { get; set; }
    public string? DiscountReason { get; set; }
    public int? ApprovedByUserId { get; set; }
    public decimal NetTotal { get; set; }
    public string PaymentMode { get; set; } = "Cash"; // Cash, Card, PanelCredit
    public decimal PaidAmount { get; set; }
    public decimal ChangeAmount { get; set; }

    // Line Items Dynamic List
    public List<AddChargeCaptureItemDTO> Items { get; set; } = new();
}
