using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Billing;



namespace JwtAuth.Services.Interfaces;

public interface IBillingService
{
    Task<Invoice> CreateInvoiceAsync(CreateInvoiceDTO dto);
    Task<Invoice?> GetInvoiceByIdAsync(int id);
    Task<List<InvoiceListVM>> GetAllInvoicesAsync(string? search, string? status, DateTime? startDate, DateTime? endDate);
    Task<bool> ProcessRefundAsync(int invoiceId, string reason);
    Task<bool> CancelInvoiceAsync(int invoiceId, string reason);
    Task<InvoicePrintDTO?> GetInvoiceForPrintAsync(int id);

    Task<(List<object> Patients, List<object> Doctors)> GetBillingDropdownsAsync();
}