using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Hospital.Shared.DTO;

namespace Hospital.Web.Controllers;

public class PharmacyController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PharmacyController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var queue = await client.GetFromJsonAsync<List<PharmacyQueueViewModel>>("PharmacyApi/PendingQueue");
        return View(queue ?? new List<PharmacyQueueViewModel>());
    }

    [HttpGet]
    public IActionResult AddStock()
    {
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> AddStock([FromBody] AddStockDTO dto)
    {
        try
        {
            // Logged-in user ki ID Claims se get karein
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int currentUserId))
            {
                dto.UserId = currentUserId;
            }
            else
            {
                // Fallback: Agar claim na mile toh direct db se pehla valid User Id lein
                dto.UserId = 1;
            }

            var client = _httpClientFactory.CreateClient("API");
            var response = await client.PostAsJsonAsync("PharmacyApi/AddStock", dto);

            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true, message = "Stock successfully add ho gaya!" });
            }

            return Json(new { success = false, message = "API level par stock save nahi ho saka." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    public async Task<IActionResult> Inventory()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("API");
            var stock = await client.GetFromJsonAsync<List<PharmacyInventoryDTO>>("PharmacyApi/AvailableStock");
            return View(stock ?? new List<PharmacyInventoryDTO>());
        }
        catch (Exception ex)
        {
            // Log error here
            ViewBag.ErrorMessage = "Stock load karne mein masla aaya hai.";
            return View(new List<PharmacyInventoryDTO>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAvailableStock()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("API");
            var response = await client.GetAsync("PharmacyApi/AvailableStock");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            return BadRequest(new { message = "Failed to load stock from API." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> DispenseMedicines([FromBody] DispenseRequestDTO dto)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("API");
            var response = await client.PostAsJsonAsync("PharmacyApi/Dispense", dto);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return Content(content, "application/json");
            }
            return BadRequest(content);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> DispenseModal(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        // Pending queue se specific prescription data fetch karein ya API endpoint banayein
        var response = await client.GetAsync("PharmacyApi/PendingQueue");
        if (!response.IsSuccessStatusCode) return NotFound();

        var queueList = await response.Content.ReadFromJsonAsync<List<PharmacyQueueViewModel>>() ?? new();
        var prescription = queueList.FirstOrDefault(x => x.RxId == id);

        if (prescription == null) return NotFound();

        return PartialView("_DispensePartial", prescription);
    }
}