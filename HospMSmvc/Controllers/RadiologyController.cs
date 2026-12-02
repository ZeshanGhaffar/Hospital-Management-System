using Hospital.Shared.ViewModels.Radiology;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;

public class RadiologyController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RadiologyController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize(Roles = "Radiologist,Admin,Doctor,LabTechnician")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("RadiologyApi/pending-orders");

        if (!response.IsSuccessStatusCode)
        {
            return View(new List<RadiologyQueueVM>());
        }

        var list = await response.Content.ReadFromJsonAsync<List<RadiologyQueueVM>>() ?? new();
        return View(list);
    }

    [Authorize(Roles = "Radiologist,Admin")]
    [HttpGet]
    public async Task<IActionResult> ProcessOrder(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"RadiologyApi/order-details/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var vm = await response.Content.ReadFromJsonAsync<RadiologyQueueVM>();
        return View(vm);
    }

    [Authorize(Roles = "Radiologist,Admin")]
    [HttpPost]
    public async Task<IActionResult> UploadReport(UploadReportRequest request)
    {
        var client = _httpClientFactory.CreateClient("API");
        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(request.DetailId.ToString()), "DetailId");
        if (!string.IsNullOrEmpty(request.RadiologistReport))
        {
            content.Add(new StringContent(request.RadiologistReport), "RadiologistReport");
        }
        if (request.ScanImage != null)
        {
            var streamContent = new StreamContent(request.ScanImage.OpenReadStream());
            content.Add(streamContent, "ScanImage", request.ScanImage.FileName);
        }

        var response = await client.PostAsync("RadiologyApi/upload-report", content);
        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Failed to upload report.";
            return RedirectToAction(nameof(ProcessOrder), new { id = request.DetailId });
        }

        TempData["Success"] = "Radiology report submitted successfully!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Radiologist,Admin,Doctor,LabTechnician")]
    [HttpGet]
    public async Task<IActionResult> History()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("RadiologyApi/completed-history");

        if (!response.IsSuccessStatusCode)
        {
            return View(new List<RadiologyQueueVM>());
        }

        var list = await response.Content.ReadFromJsonAsync<List<RadiologyQueueVM>>() ?? new();
        return View(list);
    }

    [Authorize(Roles = "Radiologist,Admin,Doctor,Patient")]
    [HttpGet("Radiology/PrintReport/{id}")]
    public async Task<IActionResult> PrintReport(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"RadiologyApi/print-report/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var vm = await response.Content.ReadFromJsonAsync<RadiologyQueueVM>();
        return View("PrintReport", vm);
    }
}
