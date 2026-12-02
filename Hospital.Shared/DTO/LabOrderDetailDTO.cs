using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.DTO;

public class LabOrderDetailDTO
{
    public int Id { get; set; }
    public int LabOrderId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public string TestCode { get; set; } = string.Empty;
    public string ResultValue { get; set; } = string.Empty;
    public string ReferenceRange { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public decimal Price { get; set; }
}

public class CreateLabOrderDTO
{
    public int PrescriptionId { get; set; }
    public int PatientId { get; set; }
    public int? DoctorId { get; set; }
    public int? VisitId { get; set; }
    public List<CreateLabOrderDetailDTO> TestItems { get; set; } = new();
}

public class CreateLabOrderDetailDTO
{
    public string TestName { get; set; } = string.Empty;
    public string TestCode { get; set; } = string.Empty;
    public string ReferenceRange { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

// Request Payloads for Sample & Status Updates
public class CollectSampleRequest
{
    public int OrderId { get; set; }
    public string SampleType { get; set; } = "Blood";
    public int UserId { get; set; }
}

public class CancelOrderRequest
{
    public int OrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
