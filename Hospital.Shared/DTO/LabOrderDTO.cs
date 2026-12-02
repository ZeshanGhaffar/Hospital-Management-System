using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class LabOrderDTO
{
    public int Id { get; set; }
    public int PrescriptionId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string MRN { get; set; } = string.Empty;
    public string GenderAge { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string OrderStatus { get; set; } = "Pending";
    public string SampleType { get; set; } = "Blood";
    public string PaymentStatus { get; set; } = "Unpaid";
    public decimal TotalAmount { get; set; }
    public List<LabOrderDetailDTO> TestItems { get; set; } = new();
}