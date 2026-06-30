//using Hospital.Shared.Models;
//using Microsoft.AspNetCore.Components.Forms;
//using Microsoft.AspNetCore.Mvc;

//namespace HospMSmvc.Controllers;

//public class TestController : Controller
//{
//    private readonly IHttpClientFactory _httpClientFactory;

//    public TestController(IHttpClientFactory httpClientFactory)
//    {
//        _httpClientFactory = httpClientFactory;
//    }

//    [HttpGet]
//    public async Task<IActionResult> Index()
//    {
//        var client = _httpClientFactory.CreateClient("API");
//        var response = await client.GetAsync("Get/Doctor");
//        if (!response.IsSuccessStatusCode)
//        {
//            return BadRequest(ModelState);
//        }
//        var doctorelist = await response.Content.ReadFromJsonAsync<List<Doctor>>();

      

//        return Ok(doctorelist);
//    }

//    [HttpGet("create")]
//    public async Task<IActionResult> Create(bool ispopup = false)
//    {
//        ViewBag.ispopup = ispopup;

       
//    }

//    [HttpPost("created")]
//    public async Task<IActionResult> CreateDoctor(Doctor doct)
//    {
//        if (!ModelState.IsValid)
//        {
//            return BadRequest(ModelState);
//        }
//        var client = _httpClientFactory.CreateClient("API");
//        var response = await client.PostAsJsonAsync("Create/Doctor", doct);
//        if (!response.IsSuccessStatusCode)
//        {
//            return BadRequest("Falied to create doctor");
//        }
//        var doctor = await response.Content.ReadFromJsonAsync<Doctor>();
//        return View(doctor);
//    }

//    [HttpGet("ById")]
//    public async Task<IActionResult> GetById(int Id)
//    {

//    }
//}
