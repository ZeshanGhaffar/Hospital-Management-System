namespace Hospital.Shared.DTO;

public class AddChargeCaptureItemDTO
{
    // Parent ChargeCapture details
    public int? PatientId { get; set; }
    public int? DoctorId { get; set; }

    // Child ChargeCaptureItem details
    public string ItemType { get; set; } = string.Empty;
    public int? ServiceOrInvestigationId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}