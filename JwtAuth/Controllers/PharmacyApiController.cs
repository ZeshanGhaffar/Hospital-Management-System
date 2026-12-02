using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Hospital.Shared.DTO;
using JwtAuth.Services.Interfaces;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PharmacyApiController : ControllerBase
{
    private readonly IPharmacyService _pharmacyService;

    public PharmacyApiController(IPharmacyService pharmacyService)
    {
        _pharmacyService = pharmacyService;
    }

    [HttpPost("AddStock")]
    public async Task<IActionResult> AddStock([FromBody] AddStockDTO dto)
    {
        if (dto.ExpiryDate <= DateTime.Now)
        {
            return BadRequest(new { success = false, message = "Expiry Date future date honi chahiye." });
        }

        var result = await _pharmacyService.AddStockAsync(dto);
        return Ok(new { success = result, message = "Enterprise Stock Added Successfully!" });
    }

    [HttpGet("AvailableStock")]
    public async Task<IActionResult> GetAvailableStock()
    {
        return Ok(await _pharmacyService.GetAvailableStockAsync());
    }

    [HttpGet("PendingQueue")]
    public async Task<IActionResult> GetPendingQueue()
    {
        return Ok(await _pharmacyService.GetPendingPrescriptionsAsync());
    }

    [HttpPost("Dispense")]
    public async Task<IActionResult> Dispense([FromBody] DispenseRequestDTO dto)
    {
        try
        {
            var result = await _pharmacyService.DispenseMedicinesAndLinkChargeAsync(dto);
            return Ok(new { success = true, message = "Medicines dispensed and billing charges linked successfully!" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}