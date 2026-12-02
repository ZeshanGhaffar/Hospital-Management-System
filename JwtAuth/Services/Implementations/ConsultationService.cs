using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class ConsultationService : IConsultationService
{
    private readonly HospitalManagementSContext _context;

    public ConsultationService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, int PrescriptionId, string Message)> SaveOrSignPrescriptionAsync(SavePrescriptionRequest request, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Fetch & Validate Appointment Status
            var appointment = await _context.appointment.FindAsync(request.AppointmentId);
            if (appointment == null)
            {
                return (false, 0, "Appointment record not found.");
            }

            if (appointment.Status == "Completed")
            {
                return (false, 0, "This consultation is already Completed and Signed. Modifications are locked.");
            }

            // 2. Fetch Existing Prescription or Init New
            var prescription = await _context.prescription
                .FirstOrDefaultAsync(p => p.AppointmentId == request.AppointmentId && p.IsActive);

            bool isNew = false;
            if (prescription == null)
            {
                prescription = new Prescription
                {
                    AppointmentId = request.AppointmentId,
                    PatientId = appointment.PatientId, // 🟢 PatientId comes from Appointment table directly
                    DoctorId = request.DoctorId,
                    VisitId = request.VisitId,
                    VitalId = (request.VitalId > 0) ? request.VitalId : null, // 🟢 Fixed nullable int conversion
                    CreatedAt = DateTime.Now,
                    CreatedBy = userId,
                    IsActive = true
                };
                isNew = true;
            }

            prescription.UpdatedAt = DateTime.Now;
            prescription.UpdatedBy = userId;

            // 3. Status Transitions Handling
            if (request.IsFinalSign)
            {
                prescription.IsDraft = false;
                prescription.Status = "Signed";
                prescription.SignedAt = DateTime.Now;

                // Update Appointment Status
                appointment.Status = "Completed";
                appointment.UpdatedAt = DateTime.Now;
                appointment.UpdatedBy = userId > 0 ? userId : request.DoctorId;
            }
            else
            {
                prescription.IsDraft = true;
                prescription.Status = "Draft";

                // Update Appointment Status
                appointment.Status = "In-Consultation";
                appointment.UpdatedAt = DateTime.Now;
                appointment.UpdatedBy = userId > 0 ? userId : request.DoctorId;
            }

            if (isNew)
            {
                _context.prescription.Add(prescription); // 🟢 Fixed: replaced 'pr' with 'prescription'
            }

            await _context.SaveChangesAsync();

            // 4. Clear Old Child Items to Prevent Duplicate Records on Re-save
            if (!isNew)
            {
                var oldDetails = _context.prescriptionDetail.Where(d => d.PrescriptionId == prescription.Id);
                _context.prescriptionDetail.RemoveRange(oldDetails);

                var oldInvs = _context.Investigation.Where(i => i.PrescriptionId == prescription.Id);
                _context.Investigation.RemoveRange(oldInvs);

                var oldAdv = _context.Advice.Where(a => a.PrescriptionId == prescription.Id);
                _context.Advice.RemoveRange(oldAdv);

                var oldFollow = _context.FollowUp.Where(f => f.PrescriptionId == prescription.Id);
                _context.FollowUp.RemoveRange(oldFollow);

                await _context.SaveChangesAsync();
            }

            // 5. Insert Medicines
            if (request.Medicines != null && request.Medicines.Any())
            {
                foreach (var med in request.Medicines)
                {
                    _context.prescriptionDetail.Add(new PrescriptionDetail
                    {
                        PrescriptionId = prescription.Id,
                        MedType = med.MedType,
                        MedicineName = med.MedicineName,
                        GenericName = med.GenericName,
                        Strength = med.Strength,
                        DosageForm = med.DosageForm,
                        Route = med.Route,
                        Frequency = med.Frequency,
                        Duration = med.Duration,
                        Instructions = med.Instructions,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        CreatedBy = userId,
                        UpdatedBy = userId,
                        IsActive = true
                    });
                }
            }

            // 6. Insert Investigations
            if (request.Investigations != null && request.Investigations.Any())
            {
                foreach (var item in request.Investigations)
                {
                    _context.Investigation.Add(new Investigation
                    {
                        PrescriptionId = prescription.Id,
                        InvestigationName = item.InvestigationName,
                        Notes = item.Notes,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        CreatedBy = userId,
                        UpdatedBy = userId,
                        IsActive = true
                    });
                }
            }

            // 7. Insert Advice
            if (request.Advice != null && request.Advice.Any())
            {
                foreach (var item in request.Advice)
                {
                    _context.Advice.Add(new Advice
                    {
                        PrescriptionId = prescription.Id,
                        AdviceText = item.AdviceText,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        CreatedBy = userId,
                        UpdatedBy = userId,
                        IsActive = true
                    });
                }
            }

            // 8. Insert Follow Up
            if (request.FollowUp != null)
            {
                _context.FollowUp.Add(new FollowUp
                {
                    PrescriptionId = prescription.Id,
                    FollowUpDate = request.FollowUp.FollowUpDate,
                    Reason = request.FollowUp.FollowUpReason,
                    MedicationAdvice = request.FollowUp.FollowUpMedicationAdvice,
                    ActionItems = request.FollowUp.FollowUpActionItems,
                    Notes = request.FollowUp.FollowUpNotes,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    CreatedBy = userId,
                    UpdatedBy = userId,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            string responseMsg = request.IsFinalSign
                ? "Prescription Signed & Consultation Completed!"
                : "Prescription Draft Saved Successfully!";

            return (true, prescription.Id, responseMsg);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, 0, $"Server Error: {ex.Message}");
        }
    }
}