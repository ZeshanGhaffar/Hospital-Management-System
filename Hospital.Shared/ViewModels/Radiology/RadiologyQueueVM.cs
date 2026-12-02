using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.ViewModels.Radiology;

public class RadiologyQueueVM
{
    public int RadiologyOrderId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? MRN { get; set; }
    public string? DoctorName { get; set; }
    public DateTime OrderDate { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public List<RadiologyItemVM> Items { get; set; } = new();
}

public class RadiologyItemVM
{
    public int DetailId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public string? Modality { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string? RadiologistReport { get; set; }
}

public class UploadReportRequest
{
    public int DetailId { get; set; }
    public string? RadiologistReport { get; set; }
    public Microsoft.AspNetCore.Http.IFormFile? ScanImage { get; set; }
}