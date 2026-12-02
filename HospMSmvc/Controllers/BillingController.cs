using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Billing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin,Receptionist,Cashier")]
public class BillingController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public BillingController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status, DateTime? startDate, DateTime? endDate)
    {
        var client = _httpClientFactory.CreateClient("API");

        string queryString = $"BillingApi/get-all?search={search}&status={status}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";
        var response = await client.GetAsync(queryString);

        List<InvoiceListVM> invoices = new();
        if (response.IsSuccessStatusCode)
        {
            invoices = await response.Content.ReadFromJsonAsync<List<InvoiceListVM>>() ?? new();
        }

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

        return View(invoices);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? patientId, int? doctorId, decimal? fee)
    {
        var client = _httpClientFactory.CreateClient("API");
        await PopulateDropdownsAsync(client, patientId, doctorId);

        return View(new CreateInvoiceDTO
        {
            PatientId = patientId ?? 0,
            DoctorId = doctorId,
            ConsultationFee = fee ?? 0
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInvoiceDTO dto)
    {
        var client = _httpClientFactory.CreateClient("API");
        dto.CreatedBy = HttpContext.Session.GetInt32("UserId") ?? 1;

        var response = await client.PostAsJsonAsync("BillingApi/create", dto);

        if (response.IsSuccessStatusCode)
        {
            var createdInvoice = await response.Content.ReadFromJsonAsync<Invoice>();
            return RedirectToAction(nameof(PrintReceipt), new { id = createdInvoice?.Id });
        }

        ModelState.AddModelError("", $"API Validation Failed: {await response.Content.ReadAsStringAsync()}");
        await PopulateDropdownsAsync(client, dto.PatientId, dto.DoctorId);
        return View(dto);
    }

    [HttpGet]
    public async Task<IActionResult> PrintReceipt(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"BillingApi/get-receipt/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var invoiceData = await response.Content.ReadFromJsonAsync<InvoicePrintDTO>();

        // Fallback if biller name is missing from API
        if (string.IsNullOrEmpty(invoiceData.BillerName))
        {
            invoiceData.BillerName = HttpContext.Session.GetString("UserName") ?? "Counter Admin";
        }

        return View(invoiceData);
    }

    [HttpPost]
    public async Task<IActionResult> Refund(int id, string reason)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync($"BillingApi/refund/{id}", reason);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Refund processing failed.";
        }
        else
        {
            TempData["Success"] = "Invoice refunded successfully.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Helper Method for Dropdowns
    private async Task PopulateDropdownsAsync(HttpClient client, int? patientId, int? doctorId)
    {
        var response = await client.GetFromJsonAsync<DropdownsResponse>("BillingApi/dropdowns");

        ViewBag.Patients = new SelectList(response?.Patients ?? new(), "Id", "Text", patientId);
        ViewBag.Doctors = new SelectList(response?.Doctors ?? new(), "Id", "Text", doctorId);
    }

}