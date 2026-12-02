using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class CreateInvoiceDTO
{
    public int PatientId { get; set; }
    public int? AppointmentId { get; set; }
    public int? DoctorId { get; set; }

    public string PatientType { get; set; } = "OPD"; 
    public string? DiscountRemarks { get; set; } 
    public string? TransactionReference { get; set; }

    public decimal ConsultationFee { get; set; }
    public decimal RegistrationFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public string PaymentMode { get; set; } = "Cash";
    public int CreatedBy { get; set; }
    public List<InvoiceItemDTO> Items { get; set; } = new List<InvoiceItemDTO>();
}

public class InvoiceItemDTO
{
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal TotalPrice => Quantity * UnitPrice;
}