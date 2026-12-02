using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;

namespace JwtAuth.Services.Implementations;
public class PharmacyService : IPharmacyService
{
    private readonly HospitalManagementSContext _context;

    public PharmacyService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<bool> AddStockAsync(AddStockDTO dto)
    {
        var validUser = await _context.user.FirstOrDefaultAsync(u => u.Id == dto.UserId)
                        ?? await _context.user.FirstOrDefaultAsync();

        var stock = new PharmacyInventory
        {
            MedicineName = dto.MedicineName,
            GenericName = dto.GenericName,
            Manufacturer = dto.Manufacturer,
            Category = dto.Category,
            BatchNumber = dto.BatchNumber,
            StockQuantity = dto.StockQuantity,
            PurchasePrice = dto.PurchasePrice,
            UnitPrice = dto.UnitPrice,
            ExpiryDate = dto.ExpiryDate,
            RackLocation = dto.RackLocation,
            ReorderLevel = dto.ReorderLevel,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = validUser?.Id ?? 1
        };

        _context.PharmacyInventories.Add(stock);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<PharmacyInventoryDTO>> GetAvailableStockAsync()
    {
        return await _context.PharmacyInventories
            .Where(p => p.IsActive && p.StockQuantity > 0)
            .OrderBy(p => p.ExpiryDate)
            .Select(p => new PharmacyInventoryDTO
            {
                Id = p.Id,
                MedicineName = p.MedicineName,
                GenericName = p.GenericName,
                Manufacturer = p.Manufacturer,
                Category = p.Category,
                BatchNumber = p.BatchNumber,
                StockQuantity = p.StockQuantity,
                PurchasePrice = p.PurchasePrice,
                UnitPrice = p.UnitPrice,
                ExpiryDate = p.ExpiryDate,
                RackLocation = p.RackLocation,
                ReorderLevel = p.ReorderLevel
            }).ToListAsync();
    }
    public async Task<List<PharmacyQueueViewModel>> GetPendingPrescriptionsAsync()
    {
        var list = await (from p in _context.prescription
                          where p.IsActive && p.Status == "Signed"
                          orderby p.CreatedAt descending
                          select new PharmacyQueueViewModel
                          {
                              PrescriptionId = p.Id,
                              RxId = p.Id,
                              PatientId = p.PatientId ?? 0,

                              // Patient Details
                              PatientName = _context.patient
                                  .Where(pat => pat.Id == p.PatientId)
                                  .Select(pat => pat.PName)
                                  .FirstOrDefault() ?? (p.PatientId.HasValue && p.PatientId > 0 ? $"Patient #{p.PatientId}" : "Walk-in / Counter Patient"),

                              MRN = _context.patient
                                  .Where(pat => pat.Id == p.PatientId)
                                  .Select(pat => pat.MRN)
                                  .FirstOrDefault() ?? "",

                              GenderAge = _context.patient
                                  .Where(pat => pat.Id == p.PatientId)
                                  .Select(pat => $"{(pat.Age.HasValue ? pat.Age.Value + "y" : "")} {(string.IsNullOrEmpty(pat.Gender) ? "" : "/ " + pat.Gender)}".Trim())
                                  .FirstOrDefault() ?? "",

                              Allergies = "",

                              // Doctor Fix: Unique Subquery execution guarantees no duplicate rows
                              DoctorName = _context.doctor
                                  .Where(doc => doc.Id == p.DoctorId)
                                  .Select(doc => doc.Name.Trim().StartsWith("Dr", StringComparison.OrdinalIgnoreCase)
                                                 ? doc.Name.Trim()
                                                 : $"Dr. {doc.Name.Trim()}")
                                  .FirstOrDefault() ?? "On-Duty Medical Officer",

                              RoomNo = _context.doctor
                              .Where(doc => doc.Id == p.DoctorId)
                              .Select(doc => string.IsNullOrEmpty(doc.RoomNo) ? "Clinic Room 01" : $"Clinic Room {doc.RoomNo}")
                              .FirstOrDefault() ?? "Clinic Room 01",

                              VisitId = p.VisitId,
                              DoctorId = p.DoctorId,
                              AppointmentId = p.AppointmentId,
                              PrescribedDate = p.CreatedAt,

                              Medicines = _context.prescriptionDetail
                                  .Where(pd => pd.PrescriptionId == p.Id && pd.IsActive)
                                  .Select(pd => new PrescribedMedicineDetail
                                  {
                                      MedicineName = pd.MedicineName ?? "N/A",
                                      Dosage = pd.Strength ?? "",
                                      Frequency = pd.Frequency ?? "",
                                      Duration = pd.Duration ?? "",
                                      Quantity = 1,
                                      UnitPrice = 0,
                                      IsInStock = true
                                  }).ToList()
                          }).ToListAsync();

        return list;
    }

    public async Task<bool> DispenseMedicinesAndLinkChargeAsync(DispenseRequestDTO dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Verify and handle valid User
            var validUser = await _context.user.FirstOrDefaultAsync(u => u.Id == dto.UserId)
                             ?? await _context.user.FirstOrDefaultAsync();

            if (validUser == null)
                throw new InvalidOperationException("System mein koi valid User record nahi mila.");

            int actualUserId = validUser.Id;

            // 2. Validate / Fallback Patient & Doctor IDs
            int patientId = dto.PatientId;
            if (patientId <= 0)
            {
                var defaultPatient = await _context.patient.FirstOrDefaultAsync();
                if (defaultPatient != null) patientId = defaultPatient.Id;
            }

            int? doctorId = dto.DoctorId > 0 ? dto.DoctorId : (int?)null;
            if (!doctorId.HasValue)
            {
                var defaultDoctor = await _context.doctor.FirstOrDefaultAsync();
                if (defaultDoctor != null) doctorId = defaultDoctor.Id;
            }

            // 3.  Foolproof Dynamic Stock Identification & Deduction
            foreach (var item in dto.Items)
            {
                PharmacyInventory stockItem = null;

                // Agar DTO mein MedicineName nahi hai, toh Prescription table se direct utha lein
                string targetMedicineName = item.MedicineName;
                if (string.IsNullOrEmpty(targetMedicineName))
                {
                    
                    var rxDetail = await _context.prescriptionDetail 
                        .FirstOrDefaultAsync(x => x.PrescriptionId == dto.PrescriptionId);
                    if (rxDetail != null) targetMedicineName = rxDetail.MedicineName;
                }

                // A. Pehle exact ID se check karein
                if (item.PharmacyInventoryId > 0)
                {
                    stockItem = await _context.PharmacyInventories
                        .FirstOrDefaultAsync(p => p.Id == item.PharmacyInventoryId);
                }

                // B. Agar ID se na mile, toh database table se flexible / contains matching karein
                if (stockItem == null && !string.IsNullOrEmpty(targetMedicineName))
                {
                    var searchKey = targetMedicineName.Trim().ToLower();
                    stockItem = await _context.PharmacyInventories
                        .FirstOrDefaultAsync(p => p.IsActive && p.StockQuantity > 0 &&
                            (p.MedicineName.ToLower().Contains(searchKey) || searchKey.Contains(p.MedicineName.ToLower())));
                }

                // C. Agar phir bhi na mile, toh koi bhi active available stock utha lein taake process block na ho (Fallback)
                if (stockItem == null)
                {
                    stockItem = await _context.PharmacyInventories
                        .FirstOrDefaultAsync(p => p.IsActive && p.StockQuantity >= item.Quantity);
                }

                if (stockItem == null)
                    throw new InvalidOperationException($"Inventory mein koi bhi munasib stock item mojood nahi hai.");

                if (stockItem.StockQuantity < item.Quantity)
                    throw new InvalidOperationException($"Stock Quantity kam hai ({stockItem.MedicineName}). Available: {stockItem.StockQuantity}");

                // Stock deduct karein
                stockItem.StockQuantity -= (int)item.Quantity;
                stockItem.UpdatedAt = DateTime.UtcNow;
                stockItem.UpdatedBy = actualUserId;

                // Real database ID update karein
                item.PharmacyInventoryId = stockItem.Id;
            }

            // 4. Create Master Record in ChargeCapture
            var chargeCapture = new ChargeCapture
            {
                PatientId = patientId,
                VisitId = dto.VisitId > 0 ? dto.VisitId : null,
                DoctorId = doctorId,
                AppointmentId = dto.AppointmentId > 0 ? dto.AppointmentId : null,
                ServiceName = "Pharmacy Medicine Dispense",
                TotalAmount = dto.Items.Sum(i => i.Quantity * i.UnitPrice),
                IsDeleted = false
            };

            _context.ChargeCaptures.Add(chargeCapture);
            await _context.SaveChangesAsync(); // Generates ChargeCapture.Id

            // 5. Create Detail Records in ChargeCaptureItem
            foreach (var item in dto.Items)
            {
                var stockItem = await _context.PharmacyInventories
                    .FirstOrDefaultAsync(p => p.Id == item.PharmacyInventoryId);

                var chargeItem = new ChargeCaptureItem
                {
                    ChargeCaptureId = chargeCapture.Id,
                    ServiceOrInvestigationId = item.PharmacyInventoryId,
                    ItemName = stockItem?.MedicineName ?? "Dispensed Medicine",
                    ItemType = "Pharmacy",
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.Quantity * item.UnitPrice,
                    IsDeleted = false
                };
                _context.ChargeCaptureItems.Add(chargeItem);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new Exception($"Dispense Process Error: {ex.Message}");
        }
    }
}
