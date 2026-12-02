using Hospital.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

namespace HospMSmvc.Controllers;

public class QueueController : Controller
{
    private readonly IHttpClientFactory _clientFactory;

    public QueueController(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<IActionResult> NurseConsole(int doctorId)
    {
        var client = _clientFactory.CreateClient("API");
        var response = await client.GetFromJsonAsync<List<QueueTokenDisplayDto>>($"api/Queue/doctor-queue/{doctorId}");
        return View(response ?? new List<QueueTokenDisplayDto>());
    }

    [HttpPost]
    public async Task<IActionResult> SaveVitals([FromBody] VitalsEntryDto dto)
    {
        var client = _clientFactory.CreateClient("API");
        var res = await client.PostAsJsonAsync("api/Queue/update-vitals", dto);
        return res.IsSuccessStatusCode ? Ok() : BadRequest();
    }

    public IActionResult DisplayScreen(int doctorId)
    {
        ViewBag.DoctorId = doctorId;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetDoctorQueueLive(int doctorId)
    {
        var client = _clientFactory.CreateClient("API");
        var response = await client.GetFromJsonAsync<List<QueueTokenDisplayDto>>($"api/Queue/doctor-queue/{doctorId}");
        return Json(response);
    }
}