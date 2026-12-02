using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;

namespace JwtAuth.Services.Implementations;

public class PrescriptionService : IPrescriptionService
{
    private readonly HospitalManagementSContext _context;

    public PrescriptionService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<bool> SavePrescriptionAndLinkChargesAsync(PrescriptionDTO dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            DateTime currentUtc = DateTime.UtcNow;

            // 1. Safe Foreign Key Validations & Castings (Fixes int? to int implicit conversion)
            int validAppointmentId = dto.AppointmentId ?? 0;
            int validPatientId = dto.PatientId ?? 0;

            if (validAppointmentId > 0 && !_context.appointment.Any(a => a.Id == validAppointmentId))
            {
                throw new InvalidOperationException($"Provided AppointmentId '{validAppointmentId}' does not exist in dbo.Appointment table.");
            }

            if (!_context.visit.Any(v => v.Id == dto.VisitId))
            {
                throw new InvalidOperationException($"Provided VisitId '{dto.VisitId}' does not exist in dbo.Visit table.");
            }

            // 2. Save Master Prescription
            var prescription = new Prescription
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentId = validAppointmentId,        // Explicitly converted int
                VisitId = dto.VisitId,
                VitalId = dto.VitalId ?? 0,                 // Explicitly converted int
                IsDraft = dto.IsDraft,
                Status = dto.Status ?? "Draft",            // Fixes Nullable Reference Warning
                IsActive = true,
                CreatedAt = currentUtc,
                UpdatedAt = currentUtc,
                CreatedBy = dto.UserId,
                UpdatedBy = dto.UserId
            };

            _context.prescription.Add(prescription);
            await _context.SaveChangesAsync();

            // 3. Save Medicines (Pharmacy Link)
            if (dto.Medicines != null && dto.Medicines.Any())
            {
                foreach (var med in dto.Medicines)
                {
                    var detail = new PrescriptionDetail
                    {
                        PrescriptionId = prescription.Id,
                        MedicineName = med.MedicineName ?? string.Empty,
                        MedType = med.MedType,
                        GenericName = med.GenericName,
                        Strength = med.Strength,
                        DosageForm = med.DosageForm,
                        Route = med.Route,
                        Frequency = med.Frequency,
                        Duration = med.Duration,
                        Instructions = med.Instructions,
                        IsActive = true,
                        CreatedAt = currentUtc,
                        UpdatedAt = currentUtc,
                        CreatedBy = dto.UserId,
                        UpdatedBy = dto.UserId
                    };
                    _context.prescriptionDetail.Add(detail);
                }
            }

            // 4. Save Lab Investigations & Link to Charge Capture (OPD Billing)
            if (dto.Investigations != null && dto.Investigations.Any())
            {
                var chargeItemsList = new List<ChargeCaptureItem>();

                foreach (var invDto in dto.Investigations)
                {
                    // A. Insert directly into dbo.Investigation using exact schema names
                    var investigation = new Investigation
                    {
                        PrescriptionId = prescription.Id,
                        InvestigationName = invDto.InvestigationName ?? "Lab Test",
                        Notes = invDto.Notes,
                        IsActive = true,
                        CreatedAt = currentUtc,
                        UpdatedAt = currentUtc,
                        CreatedBy = dto.UserId,
                        UpdatedBy = dto.UserId
                    };

                    _context.Investigation.Add(investigation);
                    await _context.SaveChangesAsync();

                    // B. Map to Charge Capture Item
                    decimal itemPrice = invDto.Price ?? 0;
                    decimal qty = 1;
                    decimal totalItemPrice = itemPrice * qty;

                    chargeItemsList.Add(new ChargeCaptureItem
                    {
                        ItemType = "Investigation",
                        ServiceOrInvestigationId = investigation.Id,
                        ItemName = investigation.InvestigationName,
                        Quantity = qty,
                        UnitPrice = itemPrice,
                        TotalPrice = totalItemPrice,
                        IsDeleted = false
                    });
                }

                // C. Save Charge Capture Master Record
                if (chargeItemsList.Any())
                {
                    var chargeCapture = new ChargeCapture
                    {
                        PatientId = validPatientId,          // Explicitly converted int
                        DoctorId = dto.DoctorId,
                        AppointmentId = dto.AppointmentId,
                        VisitId = dto.VisitId,
                        PrescriptionId = prescription.Id,
                        ServiceName = "OPD Lab Investigations",
                        Status = ChargeCaptureStatus.PendingBilling,
                        TotalAmount = chargeItemsList.Sum(x => x.TotalPrice),
                        CreatedAt = currentUtc,
                        CreatedBy = dto.UserId,
                        IsDeleted = false,
                        Items = chargeItemsList
                    };

                    _context.ChargeCaptures.Add(chargeCapture);
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}