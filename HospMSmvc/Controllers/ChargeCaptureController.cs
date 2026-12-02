using Hospital.Shared.DTO;
using Hospital.Shared.ViewModels.Billing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;

namespace HospMSmvc.Controllers;

[Authorize]
public class ChargeCaptureController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ChargeCaptureController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    
    [Authorize(Roles = "Accountant,BillingOperator,Admin")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("ChargeCaptureApi/pending");

        List<ChargeCaptureDTO> pendingCharges = new List<ChargeCaptureDTO>();

        if (response.IsSuccessStatusCode)
        {
            pendingCharges = await response.Content.ReadFromJsonAsync<List<ChargeCaptureDTO>>() ?? new List<ChargeCaptureDTO>();
        }

        return View(pendingCharges);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"ChargeCaptureApi/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var charge = await response.Content.ReadFromJsonAsync<ChargeCaptureDTO>();
        if (charge != null && charge.PatientId > 0)
        {
            var claimsResp = await client.GetAsync($"ChargeCaptureApi/patient/{charge.PatientId}/approved-claims");
            ViewBag.ApprovedClaims = claimsResp.IsSuccessStatusCode
                ? await claimsResp.Content.ReadFromJsonAsync<List<InsuranceClaimSummaryDTO>>() ?? new()
                : new List<InsuranceClaimSummaryDTO>();
        }

        return View(charge);
    }

    // UPDATED: Populate Dropdowns for Create View
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View();
    }

    // UPDATED: Re-populate Dropdowns on Validation Error
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AddChargeCaptureItemDTO dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(dto);
        }

        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("ChargeCaptureApi/create-manual", dto);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"Failed to create manual charge capture: {errorContent}");
            await PopulateDropdownsAsync();
            return View(dto);
        }

        TempData["SuccessMessage"] = "Manual Charge Capture created successfully!";
        return RedirectToAction(nameof(Index));
    }


    // POST: Process Dynamic Multi-Item Request via AJAX
    [HttpPost]
    public async Task<IActionResult> CreateMultiCharge([FromBody] CreateChargeCaptureViewModel model)
    {
        if (model == null || model.Items == null || !model.Items.Any())
        {
            return Json(new { success = false, message = "Invalid data or empty items list." });
        }

        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var response = await client.PostAsJsonAsync("ChargeCaptureApi/create-multi", model);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            return Json(new { success = false, message = $"API Error: {errorContent}" });
        }

        var result = await response.Content.ReadFromJsonAsync<dynamic>();
        TempData["SuccessMessage"] = "Multi-Item Charge Capture created successfully!";

        return Json(new { success = true, chargeId = result?.GetProperty("chargeId").GetInt32() });
    }


    [HttpGet]
    public async Task<IActionResult> History()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("ChargeCaptureApi/history");

        if (!response.IsSuccessStatusCode)
        {
            // Debugging notification for developer context
            TempData["ErrorMessage"] = $"API Error: Status Code {response.StatusCode}";
            return View(new List<ChargeCaptureDTO>());
        }

        var history = await response.Content.ReadFromJsonAsync<List<ChargeCaptureDTO>>() ?? new List<ChargeCaptureDTO>();
        return View(history);
    }

    [HttpGet]
    public async Task<IActionResult> Receipt(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"ChargeCaptureApi/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var charge = await response.Content.ReadFromJsonAsync<ChargeCaptureDTO>();
        return View(charge);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(int chargeCaptureId, ChargeCaptureItemDTO dto)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync($"ChargeCaptureApi/{chargeCaptureId}/items", dto);

        if (!response.IsSuccessStatusCode)
            TempData["ErrorMessage"] = "Failed to add item via API.";

        return RedirectToAction(nameof(Details), new { id = chargeCaptureId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int chargeCaptureId, int itemId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.DeleteAsync($"ChargeCaptureApi/{chargeCaptureId}/items/{itemId}");

        if (!response.IsSuccessStatusCode)
            TempData["ErrorMessage"] = "Failed to remove item via API.";

        return RedirectToAction(nameof(Details), new { id = chargeCaptureId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyDiscount(int chargeCaptureId, decimal discountAmount, string reason)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        var requestData = new { DiscountAmount = discountAmount, Reason = reason };
        var response = await client.PostAsJsonAsync($"ChargeCaptureApi/{chargeCaptureId}/discount", requestData);

        if (!response.IsSuccessStatusCode)
            TempData["ErrorMessage"] = "Failed to apply discount.";

        return RedirectToAction(nameof(Details), new { id = chargeCaptureId });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessBilling(int chargeCaptureId, string paymentMode)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        // Send paymentMode along with status
        var requestData = new
        {
            Status = "Billed",
            PaymentMode = string.IsNullOrEmpty(paymentMode) ? "Cash" : paymentMode
        };

        var response = await client.PostAsJsonAsync($"ChargeCaptureApi/{chargeCaptureId}/status", requestData);

        if (!response.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = "Billing process failed.";
            return RedirectToAction(nameof(Details), new { id = chargeCaptureId });
        }

        TempData["SuccessMessage"] = "Charge marked as Billed and transferred to Invoice queue.";
        return RedirectToAction(nameof(Index));
    }

    //new

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyInsurance(InsuranceSettlementSyncDTO dto)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        if (dto.PatientId <= 0 && dto.ChargeCaptureId > 0)
        {
            var getResp = await client.GetAsync($"ChargeCaptureApi/{dto.ChargeCaptureId}");
            if (getResp.IsSuccessStatusCode)
            {
                var existing = await getResp.Content.ReadFromJsonAsync<ChargeCaptureDTO>();
                if (existing != null)
                    dto.PatientId = existing.PatientId;
            }
        }

        var response = await client.PostAsJsonAsync("ChargeCaptureApi/apply-insurance", dto);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = $"Error {(int)response.StatusCode}: {body}";
            return RedirectToAction(nameof(Details), new { id = dto.ChargeCaptureId });
        }

        TempData["SuccessMessage"] = "Insurance coverage applied successfully!";
        return RedirectToAction(nameof(Details), new { id = dto.ChargeCaptureId });
    }

    // Helper Method to Load Dropdown Data from API
    private async Task PopulateDropdownsAsync()
    {
        var client = _httpClientFactory.CreateClient("API");

        try
        {
            var patients = await client.GetFromJsonAsync<List<SelectListItem>>("ChargeCaptureApi/patients-lookup") ?? new();
            ViewBag.Patients = new SelectList(patients, "Value", "Text");
        }
        catch { ViewBag.Patients = new SelectList(Enumerable.Empty<SelectListItem>()); }

        try
        {
            var doctors = await client.GetFromJsonAsync<List<SelectListItem>>("ChargeCaptureApi/doctors-lookup") ?? new();
            ViewBag.Doctors = new SelectList(doctors, "Value", "Text");
        }
        catch { ViewBag.Doctors = new SelectList(Enumerable.Empty<SelectListItem>()); }

        try
        {
            var visits = await client.GetFromJsonAsync<List<SelectListItem>>("ChargeCaptureApi/visits-lookup") ?? new();
            ViewBag.Visits = new SelectList(visits, "Value", "Text");
        }
        catch { ViewBag.Visits = new SelectList(Enumerable.Empty<SelectListItem>()); }
    }
}