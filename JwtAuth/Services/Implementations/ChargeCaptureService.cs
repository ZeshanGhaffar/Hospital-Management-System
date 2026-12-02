using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Billing;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class ChargeCaptureService : IChargeCaptureService
{
    private readonly HospitalManagementSContext _context;

    public ChargeCaptureService(HospitalManagementSContext context)
    {
        _context = context;
    }

    #region Auto & Manual Creation

    public async Task<int> CreateChargeCaptureFromPrescriptionAsync(int prescriptionId, int userId)
    {
        var prescription = await _context.prescription
            .Include(p => p.Investigations)
            .Include(p => p.Doctor)
            .FirstOrDefaultAsync(p => p.Id == prescriptionId);

        if (prescription == null)
            throw new Exception("Prescription not found");

        var existingCharge = await _context.ChargeCaptures
            .FirstOrDefaultAsync(c => c.PrescriptionId == prescriptionId);

        if (existingCharge != null)
            return existingCharge.Id;

        var chargeCapture = new ChargeCapture
        {
            PatientId = prescription.PatientId ?? 0,
            AppointmentId = prescription.AppointmentId,
            VisitId = prescription.VisitId,
            DoctorId = prescription.DoctorId,
            PrescriptionId = prescription.Id,
            Status = ChargeCaptureStatus.PendingBilling,
            CreatedBy = userId,
            CreatedAt = DateTime.Now
        };

        // 1. Consultation Fee
        decimal docFee = prescription.Doctor?.ConsultationFee ?? 2000m;
        chargeCapture.Items.Add(new ChargeCaptureItem
        {
            ItemType = "Consultation",
            ItemName = $"Consultation Fee - {prescription.Doctor?.Name ?? "Doctor"}",
            Quantity = 1,
            UnitPrice = docFee,
            TotalPrice = docFee
        });

        // 2. Investigations
        if (prescription.Investigations != null && prescription.Investigations.Any())
        {
            foreach (var inv in prescription.Investigations)
            {
                decimal testPrice = 1000m;
                chargeCapture.Items.Add(new ChargeCaptureItem
                {
                    ItemType = "Investigation",
                    ServiceOrInvestigationId = inv.Id,
                    ItemName = inv.InvestigationName,
                    Quantity = 1,
                    UnitPrice = testPrice,
                    TotalPrice = testPrice
                });
            }
        }

        chargeCapture.TotalAmount = chargeCapture.Items.Sum(x => x.TotalPrice);

        _context.ChargeCaptures.Add(chargeCapture);
        await _context.SaveChangesAsync();

        return chargeCapture.Id;
    }

    public async Task<ChargeCaptureDTO> CreateManualChargeCaptureAsync(AddChargeCaptureItemDTO dto, int userId)
    {
        var chargeCapture = new ChargeCapture
        {
            PatientId = dto.PatientId ?? 0,
            DoctorId = dto.DoctorId,
            Status = ChargeCaptureStatus.PendingBilling,
            CreatedBy = userId,
            CreatedAt = DateTime.Now,
            Items = new List<ChargeCaptureItem>
            {
                new ChargeCaptureItem
                {
                    ItemType = dto.ItemType,
                    ServiceOrInvestigationId = dto.ServiceOrInvestigationId,
                    ItemName = dto.ItemName,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    TotalPrice = dto.Quantity * dto.UnitPrice
                }
            }
        };

        chargeCapture.TotalAmount = chargeCapture.Items.Sum(i => i.TotalPrice);

        _context.ChargeCaptures.Add(chargeCapture);
        await _context.SaveChangesAsync();

        var result = await GetChargeCaptureByIdAsync(chargeCapture.Id);
        return result ?? throw new InvalidOperationException("Failed to retrieve created charge capture.");
    }

    public async Task<ChargeCaptureDTO> CreateMultiItemChargeCaptureAsync(CreateChargeCaptureViewModel model, int userId)
    {
        if (model.Items == null || !model.Items.Any())
            throw new InvalidOperationException("Cannot create charge capture without items.");

        var chargeCapture = new ChargeCapture
        {
            PatientId = model.PatientId,
            DoctorId = model.DoctorId,
            VisitId = model.VisitId,
            Status = ChargeCaptureStatus.PendingBilling,
            CreatedBy = userId,
            CreatedAt = DateTime.Now,
            Items = model.Items.Select(item => new ChargeCaptureItem
            {
                ItemType = item.ItemType,
                ServiceOrInvestigationId = item.ServiceOrInvestigationId,
                ItemName = item.ItemName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.Quantity * item.UnitPrice
            }).ToList()
        };

        // SubTotal calculation from items
        decimal itemsTotal = chargeCapture.Items.Sum(i => i.TotalPrice);

        // Apply Discount if provided
        chargeCapture.TotalAmount = Math.Max(0, itemsTotal - model.TotalDiscount);

        _context.ChargeCaptures.Add(chargeCapture);
        await _context.SaveChangesAsync();

        var result = await GetChargeCaptureByIdAsync(chargeCapture.Id);
        return result ?? throw new InvalidOperationException("Failed to retrieve created charge capture.");
    }

    
    public async Task<int> CreateOpdConsultationChargeAsync(int appointmentId, int patientId, int doctorId, decimal amount, int userId)
    {
        var chargeCapture = new ChargeCapture
        {
            PatientId = patientId,
            AppointmentId = appointmentId,
            DoctorId = doctorId,
            ServiceName = "OPD Consultation Fee",
            Status = ChargeCaptureStatus.PendingBilling,
            TotalAmount = amount,
            CreatedAt = DateTime.Now,
            CreatedBy = userId,
            IsDeleted = false,
            Items = new List<ChargeCaptureItem>
        {
            new ChargeCaptureItem
            {
                ItemType = "Consultation",
                ItemName = "Doctor OPD Consultation Fee",
                Quantity = 1,
                UnitPrice = amount,
                TotalPrice = amount,
                IsDeleted = false
            }
        }
        };

        _context.ChargeCaptures.Add(chargeCapture);
        await _context.SaveChangesAsync(); // 👈 Yahan ChargeCapture.Id generated ho gayi

        // =========================================================================
        // 🟢 STEP 4 REQUIREMENT FIX: Active Visit Creation & Linkage
        // =========================================================================
        var activeVisit = new Visit
        {
            PatientId = patientId,
            VisitDate = DateTime.Now,
            Symptoms = "OPD Consultation",
            CreatedAt = DateTime.Now
            // Agar aap ne Visit table me ChargeCaptureId / DoctorId column add kiye hain:
            // ChargeCaptureId = chargeCapture.Id,
            // DoctorId = doctorId
        };

        _context.visit.Add(activeVisit);
        await _context.SaveChangesAsync(); // 👈 Unique VisitId Generate ho gayi

        // Agar ChargeCapture Entity ke andar VisitId Property majood hai to usko Update karein:
        chargeCapture.VisitId = activeVisit.Id;
        await _context.SaveChangesAsync();
        // =========================================================================

        return chargeCapture.Id;
    }
    #endregion

    #region Read & Search Operations

    //public async Task<List<ChargeCaptureDTO>> GetPendingChargeCapturesAsync()
    //{
    //    return await _context.ChargeCaptures
    //         .Include(c => c.Patient)
    //         .Include(c => c.Doctor)
    //         .Include(c => c.Items)
    //         .Where(c => c.Status == ChargeCaptureStatus.PendingBilling || c.Status == ChargeCaptureStatus.PendingBilling)
    //         .OrderByDescending(c => c.CreatedAt)
    //         .Select(c => new ChargeCaptureDTO
    //         {
    //             Id = c.Id,
    //             MRN = c.Patient != null ? c.Patient.MRN : "N/A",
    //             PatientName = c.Patient != null ? c.Patient.PName : "Unknown",
    //             DoctorName = c.Doctor != null ? c.Doctor.Name : "N/A",
    //             ItemsCount = c.Items.Count,
    //             TotalAmount = c.TotalAmount,
    //             CreatedAt = c.CreatedAt,
    //             Status = c.Status.ToString()
    //         })
    //         .ToListAsync();
    //}

    //new

    public async Task<List<ChargeCaptureDTO>> GetPendingChargeCapturesAsync()
    {
        return await _context.ChargeCaptures
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .Include(c => c.Items)
            .Where(c => !c.IsDeleted && c.Status == ChargeCaptureStatus.PendingBilling)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new ChargeCaptureDTO
            {
                Id = c.Id,
                PatientId = c.PatientId,
                MRN = c.Patient != null ? c.Patient.MRN : "N/A",
                PatientName = c.Patient != null ? c.Patient.PName : "Unknown",
                DoctorId = c.DoctorId,
                DoctorName = c.Doctor != null ? c.Doctor.Name : "N/A",
                ItemsCount = c.Items.Count(i => !i.IsDeleted),
                TotalAmount = c.TotalAmount,
                InsuranceApprovedAmount = c.Items
                    .Where(i => !i.IsDeleted && i.ItemType == "InsuranceAdjustment")
                    .Sum(i => i.TotalPrice < 0m ? -i.TotalPrice : i.TotalPrice),
                NetPatientPayableAmount = c.TotalAmount,
                CreatedAt = c.CreatedAt,
                Status = c.Status.ToString()
            })
            .ToListAsync();
    }

    public async Task<ChargeCaptureDTO?> GetChargeCaptureByIdAsync(int chargeCaptureId)
    {
        var c = await _context.ChargeCaptures
            .Include(x => x.Patient)
            .Include(x => x.Doctor)
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == chargeCaptureId);

        return c == null ? null : MapToDTO(c);
    }

    public async Task<List<ChargeCaptureDTO>> GetChargeCapturesByPatientIdAsync(int patientId)
    {
        return await _context.ChargeCaptures
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .Include(c => c.Items)
            .Where(c => c.PatientId == patientId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => MapToDTO(c))
            .ToListAsync();
    }

    public async Task<List<ChargeCaptureDTO>> GetChargeCapturesByDateRangeAsync(DateTime startDate, DateTime endDate, string? status = null)
    {
        var query = _context.ChargeCaptures
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .Include(c => c.Items)
            .Where(c => c.CreatedAt >= startDate && c.CreatedAt <= endDate);

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<ChargeCaptureStatus>(status, true, out var statusEnum))
        {
            query = query.Where(c => c.Status == statusEnum);
        }

        return await query.OrderByDescending(c => c.CreatedAt)
            .Select(c => MapToDTO(c))
            .ToListAsync();
    }

    //public async Task<List<ChargeCaptureDTO>> GetChargeCaptureHistoryAsync()
    //{
    //    return await _context.ChargeCaptures
    //        .Include(c => c.Patient)
    //        .Include(c => c.Doctor)
    //        .Include(c => c.Items)
    //        .Where(c => c.Status != ChargeCaptureStatus.PendingBilling)
    //        .OrderByDescending(c => c.CreatedAt)
    //        .Select(c => new ChargeCaptureDTO
    //        {
    //            Id = c.Id,
    //            MRN = c.Patient != null ? c.Patient.MRN : "N/A",
    //            PatientName = c.Patient != null ? c.Patient.PName : "N/A",
    //            DoctorName = c.Doctor != null ? c.Doctor.Name : "N/A",
    //            TotalAmount = c.TotalAmount,
    //            Status = c.Status.ToString(),
    //            CreatedAt = c.CreatedAt,
    //            ItemsCount = c.Items.Count
    //        })
    //        .ToListAsync();
    //}

    //new
    public async Task<List<ChargeCaptureDTO>> GetChargeCaptureHistoryAsync()
    {
        return await _context.ChargeCaptures
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .Include(c => c.Items)
            .Where(c => !c.IsDeleted && c.Status != ChargeCaptureStatus.PendingBilling)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new ChargeCaptureDTO
            {
                Id = c.Id,
                PatientId = c.PatientId,
                MRN = c.Patient != null ? c.Patient.MRN : "N/A",
                PatientName = c.Patient != null ? c.Patient.PName : "N/A",
                DoctorId = c.DoctorId,
                DoctorName = c.Doctor != null ? c.Doctor.Name : "N/A",
                TotalAmount = c.TotalAmount,
                InsuranceApprovedAmount = c.Items
                    .Where(i => !i.IsDeleted && i.ItemType == "InsuranceAdjustment")
                    .Sum(i => i.TotalPrice < 0m ? -i.TotalPrice : i.TotalPrice),
                NetPatientPayableAmount = c.TotalAmount,
                Status = c.Status.ToString(),
                CreatedAt = c.CreatedAt,
                ItemsCount = c.Items.Count(i => !i.IsDeleted)
            })
            .ToListAsync();
    }
    #endregion

    #region Manual Item Modifications

    public async Task<bool> AddItemToChargeCaptureAsync(int chargeCaptureId, ChargeCaptureItemDTO dto)
    {
        var charge = await _context.ChargeCaptures
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == chargeCaptureId);

        if (charge == null || charge.Status != ChargeCaptureStatus.PendingBilling)
            return false;

        var newItem = new ChargeCaptureItem
        {
            ChargeCaptureId = chargeCaptureId,
            ItemType = dto.ItemType,
            ServiceOrInvestigationId = dto.ServiceOrInvestigationId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            TotalPrice = dto.Quantity * dto.UnitPrice
        };

        _context.ChargeCaptureItems.Add(newItem);
        charge.TotalAmount += newItem.TotalPrice;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveItemFromChargeCaptureAsync(int chargeCaptureId, int itemId)
    {
        var charge = await _context.ChargeCaptures
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == chargeCaptureId);

        if (charge == null || charge.Status != ChargeCaptureStatus.PendingBilling)
            return false;

        var item = charge.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return false;

        // Soft Delete implementation
        item.IsDeleted = true;
        item.DeletedAt = DateTime.Now;

        charge.TotalAmount = charge.Items.Where(i => !i.IsDeleted).Sum(i => i.TotalPrice);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateItemQuantityOrPriceAsync(int itemId, decimal quantity, decimal unitPrice)
    {
        var item = await _context.ChargeCaptureItems
            .Include(i => i.ChargeCapture)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item == null || item.ChargeCapture.Status != ChargeCaptureStatus.PendingBilling)
            return false;

        item.Quantity = quantity;
        item.UnitPrice = unitPrice;
        item.TotalPrice = quantity * unitPrice;

        var charge = await _context.ChargeCaptures
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == item.ChargeCaptureId);

        if (charge != null)
        {
            charge.TotalAmount = charge.Items.Where(i => !i.IsDeleted).Sum(x => x.TotalPrice);
        }

        return await _context.SaveChangesAsync() > 0;
    }

    #endregion

    #region Workflow & Actions




    //public async Task UpdateChargeStatusAsync(int chargeCaptureId, string status, string paymentMode, int userId)
    //{
    //    using var transaction = await _context.Database.BeginTransactionAsync();

    //    try
    //    {
    //        var charge = await _context.ChargeCaptures
    //            .Include(c => c.Items)
    //            .FirstOrDefaultAsync(c => c.Id == chargeCaptureId);

    //        if (charge == null)
    //            throw new Exception("Charge record not found");

    //        // 1. Update Charge Capture Status
    //        charge.Status = status == "Billed" ? ChargeCaptureStatus.Billed : ChargeCaptureStatus.PendingBilling;

    //        // 2. Create Invoice Entry when status marked as Billed
    //        if (status.Equals("Billed", StringComparison.OrdinalIgnoreCase))
    //        {
    //            var invoice = new Invoice
    //            {
    //                InvoiceNumber = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
    //                PatientId = charge.PatientId,
    //                AppointmentId = charge.AppointmentId,
    //                DoctorId = charge.DoctorId,
    //                TotalAmount = charge.TotalAmount,
    //                DiscountAmount = 0, // Set from charge if discount field is added on ChargeCapture
    //                NetAmount = charge.TotalAmount,
    //                PaidAmount = charge.TotalAmount,
    //                DueAmount = 0,
    //                PaymentStatus = "Paid",
    //                PaymentMode = string.IsNullOrEmpty(paymentMode) ? "Cash" : paymentMode, // 🟢 Saved in dbo.Invoice
    //                CreatedAt = DateTime.Now,
    //                CreatedBy = userId
    //            };

    //            _context.Invoice.Add(invoice);
    //        }

    //        await _context.SaveChangesAsync();
    //        await transaction.CommitAsync();
    //    }
    //    catch
    //    {
    //        await transaction.RollbackAsync();
    //        throw;
    //    }
    //}


    public async Task UpdateChargeStatusAsync(int chargeCaptureId, string status, string paymentMode, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var charge = await _context.ChargeCaptures
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == chargeCaptureId);

            if (charge == null)
                throw new Exception("Charge record not found");

            // 1. Update Charge Capture Status
            charge.Status = status == "Billed" ? ChargeCaptureStatus.Billed : ChargeCaptureStatus.PendingBilling;

            // 2. Create Invoice Entry when status marked as Billed
            if (status.Equals("Billed", StringComparison.OrdinalIgnoreCase))
            {
                var invoice = new Invoice
                {
                    InvoiceNumber = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    PatientId = charge.PatientId,
                    AppointmentId = charge.AppointmentId,
                    DoctorId = charge.DoctorId,
                    TotalAmount = charge.TotalAmount,
                    DiscountAmount = 0,
                    NetAmount = charge.TotalAmount,
                    PaidAmount = charge.TotalAmount,
                    DueAmount = 0,
                    PaymentStatus = "Paid",
                    PaymentMode = string.IsNullOrEmpty(paymentMode) ? "Cash" : paymentMode,
                    CreatedAt = DateTime.Now,
                    CreatedBy = userId
                };

                _context.Invoice.Add(invoice);

                // =========================================================
                // 🟢 YAHAN LAB ORDER STATUS UPDATE KARNE KA CODE ADD KAREIN
                // =========================================================
                var labOrders = await _context.laborder
                    .Where(l => l.PatientId == charge.PatientId && l.PaymentStatus == "Unpaid" && l.IsActive)
                    .ToListAsync();

                foreach (var lab in labOrders)
                {
                    lab.PaymentStatus = "Paid";
                }
                // =========================================================
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
    public async Task<bool> ApplyDiscountToChargeAsync(int chargeCaptureId, decimal discountAmount, string reason, int userId)
    {
        var charge = await _context.ChargeCaptures
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == chargeCaptureId);

        if (charge == null || charge.Status != ChargeCaptureStatus.PendingBilling)
            return false;

        decimal currentTotal = charge.Items.Where(i => !i.IsDeleted).Sum(x => x.TotalPrice);
        charge.TotalAmount = Math.Max(0, currentTotal - discountAmount);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> CancelOrVoidChargeCaptureAsync(int chargeCaptureId, string reason, int userId)
    {
        var charge = await _context.ChargeCaptures.FirstOrDefaultAsync(c => c.Id == chargeCaptureId);
        if (charge == null) return false;

        charge.Status = ChargeCaptureStatus.Cancelled;
        charge.IsDeleted = true;
        charge.DeletedAt = DateTime.Now;
        charge.DeletedBy = userId;

        return await _context.SaveChangesAsync() > 0;
    }

    #endregion

    public async Task<decimal> GetTariffPriceAsync(string itemType, int itemId, string paymentCategory)
    {
        // 1. First check explicit tariff rates
        var tariff = await _context.TariffPrices
            .FirstOrDefaultAsync(t => t.ItemType == itemType
                                   && t.ServiceOrInvestigationId == itemId
                                   && t.PaymentCategory == paymentCategory
                                   && t.IsActive);

        if (tariff != null)
        {
            return tariff.UnitPrice;
        }

        // 2. Fallback check (If DbContext uses custom service/test entity names)
        if (itemType == "Service")
        {
            // Change 'Services' to your actual DbContext DbSet name if different (e.g., DoctorServices)
            var service = await _context.TariffPrices
                .FirstOrDefaultAsync(t => t.ServiceOrInvestigationId == itemId && t.ItemType == "Service");
            return service?.UnitPrice ?? 0m;
        }

        var investigation = await _context.TariffPrices
            .FirstOrDefaultAsync(t => t.ServiceOrInvestigationId == itemId && t.ItemType == "Investigation");
        return investigation?.UnitPrice ?? 0m;
    }

    public async Task<List<AddChargeCaptureItemDTO>> GetPackageItemsAsync(int packageId)
    {
        var pkgItems = await _context.MedicalPackageItems
            .Where(p => p.MedicalPackageId == packageId)
            .ToListAsync();

        return pkgItems.Select(i => new AddChargeCaptureItemDTO
        {
            ItemType = i.ItemType,
            ServiceOrInvestigationId = i.ServiceOrInvestigationId,
            ItemName = i.ItemName,
            Quantity = i.DefaultQuantity,
            UnitPrice = i.StandardRate,
            TotalPrice = i.DefaultQuantity * i.StandardRate // Now compiles cleanly
        }).ToList();
    }

    public async Task<ChargeCaptureDTO> CreateEnterpriseChargeCaptureAsync(CreateChargeCaptureViewModel model, int userId)
    {
        // 1. Validate Discount Authorizations
        if (model.TotalDiscount > 0 && !model.ApprovedByUserId.HasValue)
        {
            throw new InvalidOperationException("Discount requires an approving manager selection.");
        }

        // 2. Build Entity
        var chargeCapture = new ChargeCapture
        {
            PatientId = model.PatientId,
            DoctorId = model.DoctorId,
            VisitId = model.VisitId,
            Status = ChargeCaptureStatus.PendingBilling,
            CreatedBy = userId,
            CreatedAt = DateTime.Now,
            Items = model.Items.Select(item => new ChargeCaptureItem
            {
                ItemType = item.ItemType,
                ServiceOrInvestigationId = item.ServiceOrInvestigationId,
                ItemName = item.ItemName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.Quantity * item.UnitPrice
            }).ToList()
        };

        _context.ChargeCaptures.Add(chargeCapture);
        await _context.SaveChangesAsync();

        return await GetChargeCaptureByIdAsync(chargeCapture.Id);
    }

    //new

    public async Task<int> GetOrCreatePendingChargeCaptureAsync(int patientId, int? doctorId, int userId)
    {
        var existing = await _context.ChargeCaptures
            .Where(c => c.PatientId == patientId && !c.IsDeleted && c.Status == ChargeCaptureStatus.PendingBilling)
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync();

        if (existing != null)
        {
            if (doctorId.HasValue && !existing.DoctorId.HasValue)
                existing.DoctorId = doctorId.Value;

            await _context.SaveChangesAsync();
            return existing.Id;
        }

        var newCharge = new ChargeCapture
        {
            PatientId = patientId,
            DoctorId = doctorId,
            ServiceName = "Consolidated Hospital Charges",
            Status = ChargeCaptureStatus.PendingBilling,
            TotalAmount = 0m,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.ChargeCaptures.Add(newCharge);
        await _context.SaveChangesAsync();
        return newCharge.Id;
    }

    public async Task<bool> SyncModuleChargeAsync(SyncModuleChargeDTO dto, int userId)
    {
        if (dto.PatientId <= 0 || dto.UnitPrice < 0 || dto.Quantity <= 0)
            return false;

        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var chargeId = await GetOrCreatePendingChargeCaptureAsync(dto.PatientId, dto.DoctorId, userId);
            var charge = await _context.ChargeCaptures
                .Include(c => c.Items)
                .FirstAsync(c => c.Id == chargeId);

            var lineTotal = Math.Round(dto.Quantity * dto.UnitPrice, 2);

            // Apne ChargeCaptureItem ke exact property names use karein:
            // Maslan: ChargeCaptureId, ItemName / Description, Quantity, UnitPrice, TotalPrice
            var item = new ChargeCaptureItem
            {
                ChargeCaptureId = chargeId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalPrice = lineTotal
            };

            // Agar aapke ChargeCaptureItem mein ItemName ya Description property hai toh set karein:
            // item.ItemName = $"[{dto.SourceModule}] {dto.ItemDescription}";

            _context.ChargeCaptureItems.Add(item);
            await _context.SaveChangesAsync();

            await RecalculateChargeTotalsAsync(charge);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return true;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<(bool Success, string Message)> ApplyInsuranceClaimToChargeAsync(InsuranceSettlementSyncDTO dto, int userId)
    {
        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var charge = await _context.ChargeCaptures
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == dto.ChargeCaptureId && c.PatientId == dto.PatientId && !c.IsDeleted);

            if (charge == null)
                return (false, "Charge Capture record not found for this patient.");

            if (charge.Status != ChargeCaptureStatus.PendingBilling)
                return (false, "Insurance coverage can only be applied while charge is PendingBilling.");

            // 1. Pehle se mojood InsuranceAdjustment items remove karein taake double deduction na ho
            var existingAdjustments = charge.Items
                .Where(i => i.ItemType == "InsuranceAdjustment" && !i.IsDeleted)
                .ToList();

            foreach (var adj in existingAdjustments)
            {
                adj.IsDeleted = true;
                adj.DeletedAt = DateTime.UtcNow;
               
            }

            // Gross items total calculate karein (sirf positive/non-adjustment items)
            var grossItemsTotal = charge.Items
                .Where(i => !i.IsDeleted && i.ItemType != "InsuranceAdjustment")
                .Sum(i => i.TotalPrice);

            var approved = dto.ApprovedAmount;
            string labelSuffix = "Manual / Panel Coverage";

            if (dto.InsuranceClaimId.HasValue)
            {
                var claim = await _context.Set<InsuranceClaim>()
                    .Include(c => c.Panel)
                    .FirstOrDefaultAsync(c => c.Id == dto.InsuranceClaimId.Value && c.PatientId == dto.PatientId);

                if (claim == null)
                    return (false, "Selected Insurance Claim not found.");

                if (claim.Stage != "PreAuthApproved" && claim.Stage != "Settled")
                    return (false, "Only PreAuthApproved or Settled claims can be applied to billing.");

                approved = claim.ApprovedAmount;
                labelSuffix = $"Claim #{claim.ClaimNumber}" + (claim.Panel != null ? $" ({claim.Panel.PanelName})" : "");
            }

            if (approved < 0m)
                return (false, "Approved insurance amount cannot be negative.");

            var appliedAmount = Math.Min(approved, Math.Max(0m, grossItemsTotal));

            // 2. Agar appliedAmount > 0 hai toh negative InsuranceAdjustment item add karein
            if (appliedAmount > 0m)
            {
                var adjItem = new ChargeCaptureItem
                {
                    ChargeCaptureId = charge.Id,
                    ItemType = "InsuranceAdjustment",
                    ItemName = $"Insurance Deduction - {labelSuffix}",
                    Quantity = 1,
                    UnitPrice = -appliedAmount,
                    TotalPrice = -appliedAmount,
                    IsDeleted = false
                };

                charge.Items.Add(adjItem);
                _context.ChargeCaptureItems.Add(adjItem);
            }

            // 3. TotalAmount update karein (grossItemsTotal - appliedAmount)
            var netPatientPayable = Math.Max(0m, grossItemsTotal - appliedAmount);
            charge.TotalAmount = netPatientPayable;

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return (true, $"Insurance coverage (PKR {appliedAmount:N2}) applied. Gross: PKR {grossItemsTotal:N2}, Net Patient Payable: PKR {netPatientPayable:N2}.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            var err = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Failed to sync insurance claim: {err}");
        }
    }

    public async Task<List<InsuranceClaimSummaryDTO>> GetApprovedClaimsForPatientAsync(int patientId)
    {
        return await _context.Set<InsuranceClaim>()
            .AsNoTracking()
            .Include(c => c.Panel)
            .Where(c => c.IsActive && c.PatientId == patientId && (c.Stage == "PreAuthApproved" || c.Stage == "Settled"))
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new InsuranceClaimSummaryDTO
            {
                ClaimId = c.Id,
                ClaimNumber = c.ClaimNumber,
                PanelName = c.Panel != null ? c.Panel.PanelName : "Insurance / TPA",
                Stage = c.Stage,
                EstimatedOrBilledAmount = c.EstimatedOrBilledAmount,
                ApprovedAmount = c.ApprovedAmount,
                PatientCopayAmount = c.PatientCopayAmount
            })
            .ToListAsync();
    }

    private async Task RecalculateChargeTotalsAsync(ChargeCapture charge)
    {
        var itemsSum = await _context.ChargeCaptureItems
            .Where(i => i.ChargeCaptureId == charge.Id)
            .SumAsync(i => (decimal?)i.TotalPrice) ?? 0m;

        charge.TotalAmount = itemsSum;
    }

    #region Dropdown Lookups

    public async Task<List<SelectListItem>> GetPatientsLookupAsync()
    {
        return await _context.patient
            .Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.PName} (MRN: {p.MRN})"
            })
            .ToListAsync();
    }

    public async Task<List<SelectListItem>> GetDoctorsLookupAsync()
    {
        return await _context.doctor
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            })
            .ToListAsync();
    }

    public async Task<List<SelectListItem>> GetVisitsLookupAsync()
    {
        return await _context.visit
            .Select(v => new SelectListItem
            {
                Value = v.Id.ToString(),
                Text = $"Visit #{v.Id} - {v.VisitDate.ToString("yyyy-MM-dd")}"
            })
            .ToListAsync();
    }

    #endregion

    #region Private Helpers

    private static ChargeCaptureDTO MapToDTO(ChargeCapture c)
    {
        return new ChargeCaptureDTO
        {
            Id = c.Id,
            PatientId = c.PatientId,
            PatientName = c.Patient != null ? c.Patient.PName : string.Empty,
            MRN = c.Patient != null ? c.Patient.MRN : string.Empty,
            AppointmentId = c.AppointmentId,
            DoctorId = c.DoctorId,
            DoctorName = c.Doctor != null ? c.Doctor.Name : string.Empty,
            Status = c.Status.ToString(),
            TotalAmount = c.TotalAmount,
            CreatedAt = c.CreatedAt,
            ItemsCount = c.Items.Count(i => !i.IsDeleted),
            Items = c.Items.Where(i => !i.IsDeleted).Select(i => new ChargeCaptureItemDTO
            {
                Id = i.Id,
                ItemType = i.ItemType,
                ServiceOrInvestigationId = i.ServiceOrInvestigationId,
                ItemName = i.ItemName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList()
        };
    }

    #endregion
}