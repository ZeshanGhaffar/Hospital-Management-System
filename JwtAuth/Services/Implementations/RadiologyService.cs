using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using Hospital.Shared.ViewModels.Radiology;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class RadiologyService : IRadiologyService
{
    private readonly HospitalManagementSContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public RadiologyService(HospitalManagementSContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<List<RadiologyQueueVM>> GetPendingRadiologyOrdersAsync()
    {
        return await _context.Set<RadiologyOrder>()
            .AsNoTracking()
            .Where(r => r.IsActive && r.OrderStatus == "Pending")
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.RadiologyOrderDetails)
            .OrderByDescending(r => r.OrderDate)
            .Select(r => new RadiologyQueueVM
            {
                RadiologyOrderId = r.Id,
                PatientId = r.PatientId,
                PatientName = r.Patient != null ? r.Patient.PName : "N/A",
                MRN = r.Patient != null ? r.Patient.MRN : null,
                DoctorName = r.Doctor != null ? r.Doctor.Name : "N/A",
                OrderDate = r.OrderDate,
                OrderStatus = r.OrderStatus,
                Items = r.RadiologyOrderDetails.Select(d => new RadiologyItemVM
                {
                    DetailId = d.Id,
                    TestName = d.TestName,
                    Modality = d.Modality,
                    Status = d.Status,
                    ImagePath = d.ImagePath,
                    RadiologistReport = d.RadiologistReport
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<RadiologyQueueVM?> GetRadiologyOrderDetailsAsync(int radiologyOrderId)
    {
        var r = await _context.Set<RadiologyOrder>()
            .AsNoTracking()
            .Include(x => x.Patient)
            .Include(x => x.Doctor)
            .Include(x => x.RadiologyOrderDetails)
            .FirstOrDefaultAsync(x => x.Id == radiologyOrderId);

        if (r == null) return null;

        return new RadiologyQueueVM
        {
            RadiologyOrderId = r.Id,
            PatientId = r.PatientId,
            PatientName = r.Patient != null ? r.Patient.PName : "N/A",
            MRN = r.Patient != null ? r.Patient.MRN : null,
            DoctorName = r.Doctor != null ? r.Doctor.Name : "N/A",
            OrderDate = r.OrderDate,
            OrderStatus = r.OrderStatus,
            Items = r.RadiologyOrderDetails.Select(d => new RadiologyItemVM
            {
                DetailId = d.Id,
                TestName = d.TestName,
                Modality = d.Modality,
                Status = d.Status,
                ImagePath = d.ImagePath,
                RadiologistReport = d.RadiologistReport
            }).ToList()
        };
    }

    public async Task<bool> UploadReportAndImageAsync(UploadReportRequest request, int userId)
    {
        try
        {
            var detail = await _context.Set<RadiologyOrderDetail>().FindAsync(request.DetailId);
            if (detail == null) return false;

            // Handle Image Upload safely
            if (request.ScanImage != null && request.ScanImage.Length > 0)
            {
                string webRootPath = _webHostEnvironment.WebRootPath;
                if (string.IsNullOrEmpty(webRootPath))
                {
                    webRootPath = Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
                }

                string uploadsFolder = Path.Combine(webRootPath, "uploads", "radiology");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + request.ScanImage.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await request.ScanImage.CopyToAsync(fileStream);
                }

                detail.ImagePath = "/uploads/radiology/" + uniqueFileName;
            }

            detail.RadiologistReport = request.RadiologistReport;
            detail.Status = "Reported";
            detail.ReportedDate = DateTime.Now;
            detail.ReportedBy = userId;

            await _context.SaveChangesAsync();

            // Check if all items in master order are reported, then update Master Order Status
            var masterOrder = await _context.Set<RadiologyOrder>()
                .Include(o => o.RadiologyOrderDetails)
                .FirstOrDefaultAsync(o => o.Id == detail.RadiologyOrderId);

            if (masterOrder != null && masterOrder.RadiologyOrderDetails.All(d => d.Status == "Reported"))
            {
                masterOrder.OrderStatus = "Completed";
                masterOrder.UpdatedAt = DateTime.Now;
                masterOrder.UpdatedBy = userId;
                await _context.SaveChangesAsync();
            }

            return true;
        }
        catch (Exception ex)
        {
            // Console ya Debug window mein error print karega taake crash na ho
            System.Diagnostics.Debug.WriteLine($"Error in UploadReportAndImageAsync: {ex.Message}");
            return false;
        }
    }
    public async Task<List<RadiologyQueueVM>> GetCompletedRadiologyHistoryAsync()
    {
        return await _context.Set<RadiologyOrder>()
            .AsNoTracking()
            .Where(r => r.IsActive && r.OrderStatus == "Completed")
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.RadiologyOrderDetails)
            .OrderByDescending(r => r.OrderDate)
            .Select(r => new RadiologyQueueVM
            {
                RadiologyOrderId = r.Id,
                PatientId = r.PatientId,
                PatientName = r.Patient != null ? r.Patient.PName : "N/A",
                MRN = r.Patient != null ? r.Patient.MRN : null,
                DoctorName = r.Doctor != null ? r.Doctor.Name : "N/A",
                OrderDate = r.OrderDate,
                OrderStatus = r.OrderStatus,
                Items = r.RadiologyOrderDetails.Select(d => new RadiologyItemVM
                {
                    DetailId = d.Id,
                    TestName = d.TestName,
                    Modality = d.Modality,
                    Status = d.Status,
                    ImagePath = d.ImagePath,
                    RadiologistReport = d.RadiologistReport
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<RadiologyQueueVM?> GetRadiologyReportForPrintAsync(int radiologyOrderId)
    {
        return await _context.Set<RadiologyOrder>()
            .AsNoTracking()
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.RadiologyOrderDetails)
            .Where(r => r.Id == radiologyOrderId)
            .Select(r => new RadiologyQueueVM
            {
                RadiologyOrderId = r.Id,
                PatientId = r.PatientId,
                PatientName = r.Patient != null ? r.Patient.PName : "N/A",
                MRN = r.Patient != null ? r.Patient.MRN : null,
                DoctorName = r.Doctor != null ? r.Doctor.Name : "N/A",
                OrderDate = r.OrderDate,
                OrderStatus = r.OrderStatus,
                Items = r.RadiologyOrderDetails.Select(d => new RadiologyItemVM
                {
                    DetailId = d.Id,
                    TestName = d.TestName,
                    Modality = d.Modality,
                    Status = d.Status,
                    ImagePath = d.ImagePath,
                    RadiologistReport = d.RadiologistReport
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task CreateRadiologyOrderFromPrescriptionAsync(Prescription prescription, Appointment appointment, SavePrescriptionRequest request, int userId)
    {
        if (request.Investigations == null || !request.Investigations.Any())
            return;

        // 1. Define standard Radiology / Imaging keywords
        var radiologyKeywords = new[] { "X-Ray", "CT Scan", "MRI", "Ultrasound", "ECG", "Scan" };

        // 2. Filter out only radiology tests from doctor's investigations
        var radiologyTests = request.Investigations
            .Where(inv => radiologyKeywords.Any(k => inv.InvestigationName.Contains(k, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (!radiologyTests.Any())
            return;

        // 3. Create Master Radiology Order
        var radOrder = new RadiologyOrder
        {
            PrescriptionId = prescription.Id,
            PatientId = appointment.PatientId,
            DoctorId = request.DoctorId,
            VisitId = request.VisitId,
            OrderDate = DateTime.Now,
            OrderStatus = "Pending",
            IsActive = true,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.Set<RadiologyOrder>().Add(radOrder);
        await _context.SaveChangesAsync(); // Generates radOrder.Id

        // 4. Create Radiology Order Details (Test Items)
        foreach (var inv in radiologyTests)
        {
            string modality = "X-Ray"; // Default fallback modality
            if (inv.InvestigationName.Contains("MRI", StringComparison.OrdinalIgnoreCase)) modality = "MRI";
            else if (inv.InvestigationName.Contains("CT", StringComparison.OrdinalIgnoreCase)) modality = "CT Scan";
            else if (inv.InvestigationName.Contains("Ultrasound", StringComparison.OrdinalIgnoreCase)) modality = "Ultrasound";
            else if (inv.InvestigationName.Contains("ECG", StringComparison.OrdinalIgnoreCase)) modality = "ECG";

            _context.Set<RadiologyOrderDetail>().Add(new RadiologyOrderDetail
            {
                RadiologyOrderId = radOrder.Id,
                TestName = inv.InvestigationName,
                Modality = modality,
                Status = "Pending",
                IsActive = true
            });
        }
        await _context.SaveChangesAsync();

        // 5. Auto Charge Capture Integration for Radiology Tests (Same as Pathology/Pharmacy)
        var chargeCapture = await _context.ChargeCaptures
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.VisitId == request.VisitId && c.Status == ChargeCaptureStatus.PendingBilling);

        if (chargeCapture == null)
        {
            chargeCapture = new ChargeCapture
            {
                VisitId = request.VisitId,
                PatientId = appointment.PatientId,
                DoctorId = request.DoctorId,
                Status = ChargeCaptureStatus.PendingBilling,
                CreatedAt = DateTime.Now,
                CreatedBy = userId,
                TotalAmount = 0
            };
            _context.ChargeCaptures.Add(chargeCapture);
            await _context.SaveChangesAsync();
        }

        foreach (var inv in radiologyTests)
        {
            bool exists = chargeCapture.Items.Any(i => i.ItemName == inv.InvestigationName);
            if (!exists)
            {
                decimal unitPrice = 2500; // Standard Radiology test price (or fetch from tariff)
                _context.ChargeCaptureItems.Add(new ChargeCaptureItem
                {
                    ChargeCaptureId = chargeCapture.Id,
                    ItemType = "Radiology",
                    ItemName = inv.InvestigationName,
                    Quantity = 1,
                    UnitPrice = unitPrice,
                    TotalPrice = unitPrice
                });
            }
        }

        await _context.SaveChangesAsync();

        // Recalculate total bill amount
        chargeCapture.TotalAmount = await _context.ChargeCaptureItems
            .Where(i => i.ChargeCaptureId == chargeCapture.Id)
            .SumAsync(i => i.TotalPrice);

        await _context.SaveChangesAsync();
    }
}