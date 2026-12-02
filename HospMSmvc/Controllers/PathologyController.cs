using Hospital.Shared.DTO;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HospMSmvc.Controllers;

public class PathologyController : Controller
{
    private readonly HttpClient _apiClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public PathologyController(IHttpClientFactory httpClientFactory)
    {
        _apiClient = httpClientFactory.CreateClient("API");
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    // GET: Pathology Queue Dashboard
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var response = await _apiClient.GetAsync("PathologyApi/queue");
        if (!response.IsSuccessStatusCode)
        {
            return View(new List<LabOrderDTO>());
        }

        var content = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        var dataElement = doc.RootElement.GetProperty("data");

        var queue = JsonSerializer.Deserialize<List<LabOrderDTO>>(dataElement.GetRawText(), _jsonOptions) ?? new();
        return View(queue);
    }

    // POST: Sample Collection
    [HttpPost]
    public async Task<IActionResult> CollectSample(int orderId, string sampleType)
    {
        var payload = new { orderId = orderId, sampleType = sampleType, userId = 1 };
        var response = await _apiClient.PostAsJsonAsync("PathologyApi/collect-sample", payload);

        if (response.IsSuccessStatusCode)
            return Json(new { success = true, message = "Sample successfully collect ho gaya!" });

        return Json(new { success = false, message = "Sample status update nahi ho saka." });
    }

    // POST: Save Test Results
    [HttpPost]
    public async Task<IActionResult> SaveResults([FromBody] List<LabOrderDetailDTO> results)
    {
        var response = await _apiClient.PostAsJsonAsync("PathologyApi/save-results?userId=1", results);

        if (response.IsSuccessStatusCode)
            return Json(new { success = true, message = "Lab Results save ho gaye!" });

        return Json(new { success = false, message = "Results save karne mein issue aaya." });
    }

    // POST: Cancel Order
    [HttpPost]
    public async Task<IActionResult> CancelOrder(int orderId, string reason)
    {
        var payload = new { orderId = orderId, reason = reason };
        var response = await _apiClient.PostAsJsonAsync("PathologyApi/cancel", payload);

        if (response.IsSuccessStatusCode)
            return Json(new { success = true, message = "Order successfully cancel ho gaya." });

        return Json(new { success = false, message = "Order cancel nahi ho saka." });
    }
}