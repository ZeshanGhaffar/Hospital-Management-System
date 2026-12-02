using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Doctor;
using HospMSmvc.Services.Interfaces;
using HospMSmvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace HospMSmvc.Controllers;

public class ScheduleController : Controller
{

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ICalendarService _calendarService;

    public ScheduleController(IHttpClientFactory httpClientFactory, ICalendarService calendarService)
    {
        _httpClientFactory = httpClientFactory;
        _calendarService = calendarService;
       
    }


    [Authorize(Roles = "Admin,Doctor,Receptionist")]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync("Schedule/get");

        if (!response.IsSuccessStatusCode)
        {
            return View(new List<Schedule>());
        }

        var data = await response.Content.ReadFromJsonAsync<List<Schedule>>();

        // Service call for grouping logic
        var grouped = _calendarService.GroupSchedules(data);

        return View(grouped);
    }


    [HttpGet]
    public async Task<IActionResult> CreateSchedule(int? month, int? year)
    {
        await PopulateDoctor();

        var calendarInfo = _calendarService.GetMonthCalendarInfo(month, year);

        ViewBag.StartOffset = calendarInfo.StartOffset;
        ViewBag.DaysInMonth = calendarInfo.DaysInMonth;
        ViewBag.MonthName = calendarInfo.MonthName;

        var model = new DoctorScheduleVM();

        return View(model);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateSchedule(DoctorScheduleVM model)
    {
        ModelState.Remove("Id");
        ModelState.Remove("DoctorId");
        ModelState.Remove("IsActive");

        if (!ModelState.IsValid)
        {
            await PopulateDoctor();

            return View(model);
        }

        var apiClient = _httpClientFactory.CreateClient("API");

        var apiResponse = await apiClient.PostAsJsonAsync("Schedule/createschedule", model);

        if (!apiResponse.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed To Create Schedule");

            return View(model);
        }

        TempData["SuccessMessage"] = "Schedule Created Successfully";

        //return RedirectToAction("Details");
        return RedirectToAction("Details", new { doctorId = model.DoctorId });
    }


    //( old but use in patient)
    [HttpGet]
    public async Task<IActionResult> Details(int doctorId)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Schedule/details-by-doctor/{doctorId}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var schedules = await response.Content.ReadFromJsonAsync<List<Schedule>>();

        if (schedules == null || !schedules.Any())
            return NotFound();

        var first = schedules.First();

        //  Service ko call karo for business logic
        var vm = _calendarService.BuildScheduleDetails(schedules);

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> DoctorSchedules(int doctorId)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Schedule/details-by-doctor/{doctorId}");

        if (!response.IsSuccessStatusCode)
            return View(new List<Schedule>());

        var data = await response.Content.ReadFromJsonAsync<List<Schedule>>();

        

        //  Sirf active schedules 
        var active = data?.Where(s => s.IsActive == true && s.ScheduleDetails.Any()).ToList()
             ?? new List<Schedule>();

        return View(active);
    }

   
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync($"Schedule/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var schedule = await response.Content.ReadFromJsonAsync<Schedule>();

        if (schedule == null)
            return NotFound();

        await PopulateDoctor();

        var (month, year) = await _calendarService.ExtractMonthYearFromSchedule(schedule);

        var calendarInfo = _calendarService.GetMonthCalendarInfo(month, year);

        ViewBag.StartOffset = calendarInfo.StartOffset;
        ViewBag.DaysInMonth = calendarInfo.DaysInMonth;
        ViewBag.MonthName = calendarInfo.MonthName;

        var vm = _calendarService.MapToDoctorScheduleVM(schedule);

        return View("CreateSchedule", vm);
    }



    //new
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Edit(DoctorScheduleVM model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDoctor();
            return View("CreateSchedule", model);
        }

        var client = _httpClientFactory.CreateClient("API");

        try
        {
            //  API ko call karo
            var response = await client.PutAsJsonAsync($"Schedule/{model.Id}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Updated Successfully";
                return RedirectToAction("DoctorSchedules", new { doctorId = model.DoctorId });
            }

            ModelState.AddModelError("", "Update failed");
            await PopulateDoctor();
            return View("CreateSchedule", model);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            await PopulateDoctor();
            return View("CreateSchedule", model);
        }
    }

   

    //new

    public async Task<IActionResult> History(int doctorId)
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync($"Schedule/history/{doctorId}");

        if (!response.IsSuccessStatusCode)
            return View(new List<ScheduleDetailsVM>());

        var json = await response.Content.ReadAsStringAsync();

        var data = JsonSerializer.Deserialize<List<Schedule>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
        });

        if (data == null)
            return View(new List<ScheduleDetailsVM>());

        var vmList = _calendarService.MapToScheduleDetailsVM(data);
        return View(vmList);
    }














    //------------------
    //DoctorList access methodh

    private async Task PopulateDoctor()
    {
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.GetAsync("Doctor/get");
        if (response.IsSuccessStatusCode)
        {
            var doctors = await response.Content.ReadFromJsonAsync<List<Doctor>>();
            ViewBag.Doctors = doctors;
        }


        //var doctor = await response.Content.ReadFromJsonAsync<List<Doctor>>();
        //ViewBag.Doctors = doctor;

        var deptResponse = await client.GetAsync("Department/get");
        if (deptResponse.IsSuccessStatusCode)
        {
            var departments = await deptResponse.Content.ReadFromJsonAsync<List<Department>>();
            ViewBag.Departments = departments;
        }
    }
}
