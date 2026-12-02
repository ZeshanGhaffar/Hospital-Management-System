using Hospital.Shared.DTO;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrescriptionApiController : ControllerBase
{
    private readonly IPrescriptionService _prescriptionService;

    public PrescriptionApiController(IPrescriptionService prescriptionService)
    {
        _prescriptionService = prescriptionService;
    }

    [HttpPost("Create")]
    public async Task<IActionResult> CreatePrescription([FromBody] PrescriptionDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _prescriptionService.SavePrescriptionAndLinkChargesAsync(dto);
        if (result)
            return Ok(new { success = true, message = "Prescription and Lab charges linked successfully!" });

        return StatusCode(500, "An error occurred while saving prescription.");
    }
}