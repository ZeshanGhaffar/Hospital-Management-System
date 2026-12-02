using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

[Authorize(Roles = "Admin,Pharmacist,InventoryManager")]
public class SCMController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public SCMController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    // 1. PO List
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var pos = await client.GetFromJsonAsync<List<PurchaseOrder>>("SCM/purchase-orders") ?? new();
        return View(pos);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var po = await client.GetFromJsonAsync<PurchaseOrder>($"SCM/purchase-order/{id}");
        if (po == null) return NotFound();
        return View(po);
    }

    // 2. Create PO (GET)
    [HttpGet]
    public async Task<IActionResult> CreatePO()
    {
        await LoadSCMDropdownsAsync();
        return View(new PurchaseOrder());
    }

    // 3. Create PO (POST)
    [HttpPost]
    public async Task<IActionResult> CreatePO(PurchaseOrder po)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("SCM/purchase-order/create", po);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        await LoadSCMDropdownsAsync();
        ModelState.AddModelError("", "Failed to generate Purchase Order.");
        return View(po);
    }

    // 4. Receive Goods & Update Batches (GET)
    [HttpGet]
    public async Task<IActionResult> ReceivePO(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        var po = await client.GetFromJsonAsync<PurchaseOrder>($"SCM/purchase-order/{id}");
        if (po == null) return NotFound();
        return View(po);
    }

    // 5. Receive Goods & Update Batches (POST)
    [HttpPost]
    public async Task<IActionResult> ReceivePO(int id, List<BatchReceiveDto> batches)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync($"SCM/purchase-order/receive/{id}", batches);
        if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

        ModelState.AddModelError("", "Failed to receive goods.");
        return RedirectToAction(nameof(ReceivePO), new { id });
    }

    // 6. Expiry Alerts View
    [HttpGet]
    public async Task<IActionResult> ExpiryAlerts()
    {
        var client = _httpClientFactory.CreateClient("API");
        var batches = await client.GetFromJsonAsync<List<InventoryBatch>>("SCM/expiry-alerts?days=90") ?? new();
        return View(batches);
    }

    // 7. Low Stock Alerts View
    [HttpGet]
    public async Task<IActionResult> LowStock()
    {
        var client = _httpClientFactory.CreateClient("API");
        var items = await client.GetFromJsonAsync<List<InventoryItem>>("SCM/low-stock-alerts") ?? new();
        return View(items);
    }

    private async Task LoadSCMDropdownsAsync()
    {
        var client = _httpClientFactory.CreateClient("API");

        // Yahan API ke naye routes set kar dein
        var suppliers = await client.GetFromJsonAsync<List<Supplier>>("SCM/suppliers") ?? new();
        ViewBag.Suppliers = new SelectList(suppliers, "Id", "SupplierName");

        var items = await client.GetFromJsonAsync<List<InventoryItem>>("SCM/inventory-items") ?? new();
        ViewBag.InventoryItems = items;
    }
}
