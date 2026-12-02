using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Billing;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Services.Implementations;

public class BillingService : IBillingService
{
    private readonly HospitalManagementSContext _context;

    public BillingService(HospitalManagementSContext context)
    {
        _context = context;
    }

    public async Task<Invoice> CreateInvoiceAsync(CreateInvoiceDTO dto)
    {
        decimal itemsTotal = dto.Items.Sum(x => x.Quantity * x.UnitPrice);
        decimal subTotal = dto.ConsultationFee + dto.RegistrationFee + itemsTotal;
        decimal netAmount = subTotal - dto.DiscountAmount;

        var invoice = new Invoice
        {
            InvoiceNumber = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
            PatientId = dto.PatientId,
            AppointmentId = dto.AppointmentId,
            DoctorId = dto.DoctorId,
            ConsultationFee = dto.ConsultationFee,
            RegistrationFee = dto.RegistrationFee,
            TotalAmount = subTotal,
            DiscountAmount = dto.DiscountAmount,
            NetAmount = netAmount,
            PaidAmount = netAmount,
            PaymentStatus = "Paid",
            PaymentMode = dto.PaymentMode,
            CreatedBy = dto.CreatedBy,
            CreatedAt = DateTime.Now,
            IsRefunded = false
        };

        if (dto.ConsultationFee > 0)
        {
            invoice.InvoiceDetails.Add(new InvoiceDetail
            {
                ItemName = "Consultation Fee",
                Quantity = 1,
                UnitPrice = dto.ConsultationFee,
                TotalPrice = dto.ConsultationFee
            });
        }

        if (dto.RegistrationFee > 0)
        {
            invoice.InvoiceDetails.Add(new InvoiceDetail
            {
                ItemName = "Registration Fee",
                Quantity = 1,
                UnitPrice = dto.RegistrationFee,
                TotalPrice = dto.RegistrationFee
            });
        }

        foreach (var item in dto.Items)
        {
            invoice.InvoiceDetails.Add(new InvoiceDetail
            {
                ItemName = item.ItemName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.Quantity * item.UnitPrice
            });
        }

        _context.Invoice.Add(invoice);
        if (dto.AppointmentId.HasValue)
        {
            var labOrders = await _context.laborder
                .Where(l => l.PatientId == dto.AppointmentId && l.IsActive)
                .ToListAsync();

            foreach (var lab in labOrders)
            {
                // Aapke database mein jo bhi column ya property payment ke liye ho (misal ke taur par PaymentStatus ya IsPaid)
                lab.PaymentStatus = "Paid";
            }
        }
        await _context.SaveChangesAsync();
        return invoice;
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(int id)
    {
        return await _context.Invoice
            .Include(i => i.Patient)
            .Include(i => i.Doctor)
            .Include(i => i.InvoiceDetails)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<InvoiceListVM>> GetAllInvoicesAsync(string? search, string? status, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.Invoice
            .Include(i => i.Patient)
            .Include(i => i.Doctor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(i => i.InvoiceNumber.ToLower().Contains(search)
                                  || (i.Patient != null && i.Patient.PName.ToLower().Contains(search))
                                  || (i.Patient != null && i.Patient.MRN.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(i => i.PaymentStatus == status);
        }

        if (startDate.HasValue)
        {
            query = query.Where(i => i.CreatedAt >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            query = query.Where(i => i.CreatedAt <= endDate.Value.Date.AddDays(1).AddTicks(-1));
        }

        return await query
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new InvoiceListVM
            {
                Id = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                PatientName = i.Patient != null ? i.Patient.PName : "N/A",
                MRN = i.Patient != null ? i.Patient.MRN : "N/A",
                DoctorName = i.Doctor != null ? i.Doctor.Name : "N/A",
                NetAmount = i.NetAmount,
                PaymentStatus = i.PaymentStatus,
                PaymentMode = i.PaymentMode,
                CreatedAt = i.CreatedAt,
                IsRefunded = i.IsRefunded
            })
            .ToListAsync();
    }

    public async Task<bool> ProcessRefundAsync(int invoiceId, string reason)
    {
        var invoice = await _context.Invoice.FindAsync(invoiceId);
        if (invoice == null || invoice.IsRefunded || invoice.PaymentStatus == "Cancelled")
            return false;

        invoice.IsRefunded = true;
        invoice.PaymentStatus = "Refunded";
        invoice.RefundReason = reason;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelInvoiceAsync(int invoiceId, string reason)
    {
        var invoice = await _context.Invoice.FindAsync(invoiceId);
        if (invoice == null || invoice.PaymentStatus == "Cancelled")
            return false;

        invoice.PaymentStatus = "Cancelled";
        invoice.RefundReason = reason;

        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<InvoicePrintDTO?> GetInvoiceForPrintAsync(int id)
    {
        var invoice = await _context.Invoice
            .Include(i => i.Patient)
            .Include(i => i.Doctor)
            .Include(i => i.InvoiceDetails)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null) return null;

        return new InvoicePrintDTO
        {
            InvoiceNo = invoice.InvoiceNumber,
            InvoiceDate = invoice.CreatedAt,
            PatientName = invoice.Patient?.PName ?? "N/A",
            MRN = invoice.Patient?.MRN ?? "N/A",
            DoctorName = invoice.Doctor != null ? $"Dr. {invoice.Doctor.Name}" : "N/A",
            PaymentMode = invoice.PaymentMode,
            SubTotal = invoice.TotalAmount,
            Discount = invoice.DiscountAmount,
            NetPaid = invoice.NetAmount,
            Items = invoice.InvoiceDetails.Select(d => new InvoiceItemDTO
            {
                ItemName = d.ItemName,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice
            }).ToList()
        };
    }

    public async Task<(List<object> Patients, List<object> Doctors)> GetBillingDropdownsAsync()
    {
        var patients = await _context.patient
            .Select(p => new { Id = p.Id, Text = $"{p.PName} (MRN: {p.MRN})" })
            .Cast<object>()
            .ToListAsync();

        var doctors = await _context.doctor
            .Select(d => new { Id = d.Id, Text = $"Dr. {d.Name}" })
            .Cast<object>()
            .ToListAsync();

        return (patients, doctors);
    }
}