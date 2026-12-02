using System;
using System.Collections.Generic;

namespace Hospital.Shared.DTO;

public class DispenseRequestDTO
{
    public int PrescriptionId { get; set; }
    public int PatientId { get; set; }
    public int VisitId { get; set; }
    public int? DoctorId { get; set; }
    public int? AppointmentId { get; set; }
    public int UserId { get; set; }
    public List<DispenseItemDTO> Items { get; set; } = new();
}

public class DispenseItemDTO
{
    public int PharmacyInventoryId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class PharmacyInventoryDTO
{
    public int Id { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? Manufacturer { get; set; }
    public string? Category { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string? RackLocation { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsLowStock => StockQuantity <= ReorderLevel;
    public bool IsNearExpiry => ExpiryDate <= DateTime.Now.AddDays(60);
}

public class AddStockDTO
{
    public string MedicineName { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? Manufacturer { get; set; }
    public string? Category { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string? RackLocation { get; set; }
    public int ReorderLevel { get; set; } = 10;
    public int UserId { get; set; }
}

public class PharmacyQueueViewModel
{
    public int PrescriptionId { get; set; }
    public int RxId { get; set; }
    public int PatientId { get; set; }
    public int VisitId { get; set; }
    public int? DoctorId { get; set; }
    public int? AppointmentId { get; set; }

    public string PatientName { get; set; } = string.Empty;
    public string MRN { get; set; } = string.Empty;
    public string GenderAge { get; set; } = string.Empty;
    public string Allergies { get; set; } = "N/A"; // Missing Property Added

    public string DoctorName { get; set; } = string.Empty;
    public string EncounterType { get; set; } = "OPD";
    public DateTime PrescribedDate { get; set; }
    public string Priority { get; set; } = "Routine";
    public string PaymentStatus { get; set; } = "Unpaid";
    public string RoomNo { get; set; } = string.Empty;
    public List<PrescribedMedicineDetail> PrescribedMedicines { get; set; } = new();
    public List<PrescribedMedicineDetail> Medicines { get; set; } = new();
}

public class PrescribedMedicineDetail
{
    public int PharmacyInventoryId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; } = 0;
    public bool IsInStock { get; set; } = true;
}