using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class InvoicePrintDTO
{
    public string HospitalName { get; set; } = "CITY CARE HOSPITAL";
    public string BranchAddress { get; set; } = "Main Boulevard, Phase 5, Lahore";
    public string ContactNumber { get; set; } = "UAN: +92 42 111 222 333";
    public string InvoiceNo { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string PatientName { get; set; }
    public string MRN { get; set; }
    public string DoctorName { get; set; }
    public string PaymentMode { get; set; }
    public string BillerName { get; set; } = "Admin";

    public string ItemName { get; set; } = string.Empty;
   
    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal NetPaid { get; set; }
    public List<InvoiceItemDTO> Items { get; set; } = new List<InvoiceItemDTO>();
}
