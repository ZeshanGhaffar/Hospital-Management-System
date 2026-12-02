using Hospital.Shared.DTO;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BillingApiController : ControllerBase
{
    private readonly IBillingService _billingService;

    public BillingApiController(IBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? status, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var invoices = await _billingService.GetAllInvoicesAsync(search, status, startDate, endDate);
        return Ok(invoices);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var invoice = await _billingService.GetInvoiceByIdAsync(id);
        if (invoice == null) return NotFound();
        return Ok(invoice);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var result = await _billingService.CreateInvoiceAsync(dto);
        return Ok(result);
    }

    [HttpPost("refund/{id}")]
    public async Task<IActionResult> Refund(int id, [FromBody] string reason)
    {
        var success = await _billingService.ProcessRefundAsync(id, reason);
        if (!success) return BadRequest("Refund failed or invoice invalid.");
        return Ok(new { Message = "Invoice refunded successfully" });
    }

    [HttpPost("cancel/{id}")]
    public async Task<IActionResult> Cancel(int id, [FromBody] string reason)
    {
        var success = await _billingService.CancelInvoiceAsync(id, reason);
        if (!success) return BadRequest("Cancellation failed.");
        return Ok(new { Message = "Invoice cancelled successfully" });
    }

    [HttpGet("get-receipt/{id}")]
    public async Task<IActionResult> GetReceipt(int id)
    {
        var receipt = await _billingService.GetInvoiceForPrintAsync(id);
        if (receipt == null) return NotFound();

        return Ok(receipt);
    }

    [HttpGet("dropdowns")]
    public async Task<IActionResult> GetDropdowns()
    {
        var (patients, doctors) = await _billingService.GetBillingDropdownsAsync();
        return Ok(new { Patients = patients, Doctors = doctors });
    }
}