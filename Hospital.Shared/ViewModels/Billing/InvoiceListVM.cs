using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Billing;

public class InvoiceListVM
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string MRN { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public decimal NetAmount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string PaymentMode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsRefunded { get; set; }
}