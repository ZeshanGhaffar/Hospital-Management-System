using Hospital.Shared.DTO;
using Hospital.Shared.Models;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SCMController : ControllerBase
{
    private readonly ISCMService _scmService;
    public SCMController(ISCMService scmService) => _scmService = scmService;

    [HttpGet("purchase-orders")]
    public async Task<IActionResult> GetPOs() => Ok(await _scmService.GetAllPurchaseOrdersAsync());

    [HttpGet("purchase-order/{id}")]
    public async Task<IActionResult> GetPO(int id)
    {
        var po = await _scmService.GetPurchaseOrderByIdAsync(id);
        if (po == null) return NotFound();
        return Ok(po);
    }

    [HttpPost("purchase-order/create")]
    public async Task<IActionResult> CreatePO([FromBody] PurchaseOrder po)
    {
        var success = await _scmService.CreatePurchaseOrderAsync(po);
        if (!success) return BadRequest("Failed to create Purchase Order.");
        return Ok(new { message = "Purchase Order created successfully." });
    }

    [HttpPost("purchase-order/receive/{id}")]
    public async Task<IActionResult> ReceivePO(int id, [FromBody] List<BatchReceiveDto> batches)
    {
        var success = await _scmService.ReceivePurchaseOrderAsync(id, batches);
        if (!success) return BadRequest("Failed to receive PO or already received.");
        return Ok(new { message = "Stock received and batches updated successfully." });
    }

    [HttpGet("expiry-alerts")]
    public async Task<IActionResult> GetExpiryAlerts([FromQuery] int days = 90) =>
        Ok(await _scmService.GetNearExpiryBatchesAsync(days));

    [HttpGet("low-stock-alerts")]
    public async Task<IActionResult> GetLowStock() =>
        Ok(await _scmService.GetLowStockItemsAsync());

    [HttpGet("suppliers")]
    public async Task<IActionResult> GetSuppliers() =>
    Ok(await _scmService.GetAllSuppliersAsync());

    [HttpGet("inventory-items")]
    public async Task<IActionResult> GetInventoryItems() =>
        Ok(await _scmService.GetAllInventoryItemsAsync());
}