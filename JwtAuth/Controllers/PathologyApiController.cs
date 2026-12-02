using Hospital.Shared.DTO;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PathologyApiController : ControllerBase
{
    private readonly ILabRepository _labRepository;

    public PathologyApiController(ILabRepository labRepository)
    {
        _labRepository = labRepository;
    }

    [HttpGet("queue")]
    public async Task<IActionResult> GetQueue()
    {
        var data = await _labRepository.GetLabQueueAsync();
        return Ok(new { success = true, data });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _labRepository.GetLabOrderByIdAsync(id);
        if (data == null)
            return NotFound(new { success = false, message = "Record nahi mila" });

        return Ok(new { success = true, data });
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateLabOrderDTO dto)
    {
        bool result = await _labRepository.CreateOrderAsync(dto);
        if (result)
            return Ok(new { success = true, message = "Lab order create ho gaya." });

        return BadRequest(new { success = false, message = "Lab order create nahi ho saka." });
    }

    [HttpPost("collect-sample")]
    public async Task<IActionResult> CollectSample([FromBody] CollectSampleRequest request)
    {
        bool result = await _labRepository.CollectSampleAsync(request.OrderId, request.SampleType, request.UserId);
        if (result)
            return Ok(new { success = true, message = "Sample status update ho gaya." });

        return BadRequest(new { success = false, message = "Sample collection fail ho gaya." });
    }

    [HttpPost("save-results")]
    public async Task<IActionResult> SaveResults([FromBody] List<LabOrderDetailDTO> results, [FromQuery] int userId = 1)
    {
        bool result = await _labRepository.SaveTestResultsAsync(results, userId);
        if (result)
            return Ok(new { success = true, message = "Results save ho gaye." });

        return BadRequest(new { success = false, message = "Results save nahi ho sake." });
    }

    [HttpPost("cancel")]
    public async Task<IActionResult> CancelOrder([FromBody] CancelOrderRequest request)
    {
        bool result = await _labRepository.CancelLabOrderAsync(request.OrderId, request.Reason);
        if (result)
            return Ok(new { success = true, message = "Order cancel ho gaya." });

        return BadRequest(new { success = false, message = "Cancellation fail ho gaya." });
    }
}
