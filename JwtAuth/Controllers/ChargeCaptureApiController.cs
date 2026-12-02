using Hospital.Shared.DTO;
using Hospital.Shared.ViewModels.Billing;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ChargeCaptureApiController : ControllerBase
{
    private readonly IChargeCaptureService _chargeCaptureService;

    public ChargeCaptureApiController(IChargeCaptureService chargeCaptureService)
    {
        _chargeCaptureService = chargeCaptureService;
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var data = await _chargeCaptureService.GetPendingChargeCapturesAsync();
        return Ok(data);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var data = await _chargeCaptureService.GetChargeCaptureHistoryAsync();
        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var charge = await _chargeCaptureService.GetChargeCaptureByIdAsync(id);
        if (charge == null) return NotFound();
        return Ok(charge);
    }


    [HttpGet("lookup-price")]
    public async Task<IActionResult> GetPrice(string itemType, int itemId, string paymentCategory)
    {
        var rate = await _chargeCaptureService.GetTariffPriceAsync(itemType, itemId, paymentCategory);
        return Ok(new { unitPrice = rate });
    }

    [HttpPost("create-manual")]
    public async Task<IActionResult> CreateManual([FromBody] AddChargeCaptureItemDTO dto)
    {
        var userId = int.TryParse(Request.Headers["UserId"], out var id) ? id : 1;
        var result = await _chargeCaptureService.CreateManualChargeCaptureAsync(dto, userId);
        return Ok(result);
    }

    [HttpPost("create-multi")]
    public async Task<IActionResult> CreateMulti([FromBody] CreateChargeCaptureViewModel model)
    {
        if (model == null || model.Items == null || !model.Items.Any())
            return BadRequest("Invalid charge capture payload or empty items list.");

        var userId = int.TryParse(Request.Headers["UserId"], out var id) ? id : 1;
        var result = await _chargeCaptureService.CreateMultiItemChargeCaptureAsync(model, userId);

        return Ok(new { success = true, chargeId = result.Id });
    }


    [HttpPost("{chargeCaptureId}/items")]
    public async Task<IActionResult> AddItem(int chargeCaptureId, [FromBody] ChargeCaptureItemDTO dto)
    {
        await _chargeCaptureService.AddItemToChargeCaptureAsync(chargeCaptureId, dto);
        return Ok();
    }

    [HttpDelete("{chargeCaptureId}/items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int chargeCaptureId, int itemId)
    {
        await _chargeCaptureService.RemoveItemFromChargeCaptureAsync(chargeCaptureId, itemId);
        return Ok();
    }

    [HttpPost("{chargeCaptureId}/discount")]
    public async Task<IActionResult> ApplyDiscount(int chargeCaptureId, [FromBody] DiscountRequestDTO dto)
    {
        var userId = int.TryParse(Request.Headers["UserId"], out var id) ? id : 1;
        await _chargeCaptureService.ApplyDiscountToChargeAsync(chargeCaptureId, dto.DiscountAmount, dto.Reason, userId);
        return Ok();
    }

    //new

    [HttpPost("sync-module-charge")]
    public async Task<IActionResult> SyncModuleCharge([FromBody] SyncModuleChargeDTO dto)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 1;
        var ok = await _chargeCaptureService.SyncModuleChargeAsync(dto, userId);
        return ok
            ? Ok(new { success = true })
            : BadRequest(new { success = false, message = "Invalid module charge payload." });
    }

    [HttpPost("apply-insurance")]
    public async Task<IActionResult> ApplyInsurance([FromBody] InsuranceSettlementSyncDTO dto)
    {
        var userId = int.TryParse(Request.Headers["UserId"].FirstOrDefault(), out var id) ? id : 1;
        var res = await _chargeCaptureService.ApplyInsuranceClaimToChargeAsync(dto, userId);

        if (!res.Success)
            return BadRequest(res.Message);

        return Ok(new { success = true, message = res.Message });
    }

    [HttpGet("patient/{patientId}/approved-claims")]
    public async Task<IActionResult> GetApprovedClaims(int patientId)
    {
        var claims = await _chargeCaptureService.GetApprovedClaimsForPatientAsync(patientId);
        return Ok(claims);
    }

    //[HttpPost("{chargeCaptureId}/status")]
    //public async Task<IActionResult> UpdateStatus(int chargeCaptureId, [FromBody] string status)
    //{
    //    var userId = int.TryParse(Request.Headers["UserId"], out var id) ? id : 1;
    //    await _chargeCaptureService.UpdateChargeStatusAsync(chargeCaptureId, status, userId);
    //    return Ok();
    //}
    [HttpPost("{chargeCaptureId}/status")]
    public async Task<IActionResult> UpdateStatus(int chargeCaptureId, [FromBody] UpdateChargeStatusDTO dto)
    {
        var userId = int.TryParse(Request.Headers["UserId"], out var id) ? id : 1;
        await _chargeCaptureService.UpdateChargeStatusAsync(chargeCaptureId, dto.Status, dto.PaymentMode, userId);
        return Ok();
    }

    [HttpGet("expand-package/{packageId}")]
    public async Task<IActionResult> ExpandPackage(int packageId)
    {
        var items = await _chargeCaptureService.GetPackageItemsAsync(packageId);
        return Ok(items);
    }

    // LOOKUP ENDPOINTS FOR DROPDOWNS
    [HttpGet("patients-lookup")]
    public async Task<IActionResult> GetPatientsLookup()
    {
        var data = await _chargeCaptureService.GetPatientsLookupAsync();
        return Ok(data);
    }

    [HttpGet("doctors-lookup")]
    public async Task<IActionResult> GetDoctorsLookup()
    {
        var data = await _chargeCaptureService.GetDoctorsLookupAsync();
        return Ok(data);
    }

    [HttpGet("visits-lookup")]
    public async Task<IActionResult> GetVisitsLookup()
    {
        var data = await _chargeCaptureService.GetVisitsLookupAsync();
        return Ok(data);
    }
}

public record DiscountRequestDTO(decimal DiscountAmount, string Reason);
public record UpdateChargeStatusDTO(string Status, string PaymentMode);