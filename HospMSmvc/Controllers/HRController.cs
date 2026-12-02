using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Staff;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Admin,HRManager")]
public class HRController : Controller
{
    private readonly HttpClient _httpClient;

    public HRController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("API");
    }

    public async Task<IActionResult> Roster(DateTime? date)
    {
        var targetDate = date ?? DateTime.Today;
        // 🟢 2. Shuru ka "api/" hata diya gaya hai
        var rosters = await _httpClient.GetFromJsonAsync<List<DutyRoster>>($"hrapi/rosters?date={targetDate:yyyy-MM-dd}") ?? new();
        var staffList = await _httpClient.GetFromJsonAsync<List<StaffLookupViewModel>>("hrapi/staff-lookup") ?? new();
        ViewBag.StaffList = new SelectList(staffList, "Id", "Name");
        ViewBag.SelectedDate = targetDate.ToString("yyyy-MM-dd");
        return View(rosters);
    }

    [HttpPost]
    public async Task<IActionResult> AssignRoster(DutyRoster roster)
    {
        // 🟢 Shuru ka "api/" hata diya gaya hai
        await _httpClient.PostAsJsonAsync("hrapi/assign-roster", roster);
        return RedirectToAction(nameof(Roster));
    }

    public async Task<IActionResult> Attendance(DateTime? date)
    {
        var targetDate = date ?? DateTime.Today;
        // 🟢 Shuru ka "api/" hata diya gaya hai
        var attendances = await _httpClient.GetFromJsonAsync<List<StaffAttendance>>($"hrapi/attendance?date={targetDate:yyyy-MM-dd}") ?? new();

        var staffList = await _httpClient.GetFromJsonAsync<List<StaffLookupViewModel>>("hrapi/staff-lookup") ?? new();
        ViewBag.StaffList = new SelectList(staffList, "Id", "Name");
        ViewBag.SelectedDate = targetDate.ToString("yyyy-MM-dd");
        return View(attendances);
    }

    [HttpPost]
    public async Task<IActionResult> MarkAttendance(StaffAttendance attendance)
    {
        // 🟢 Shuru ka "api/" hata diya gaya hai
        await _httpClient.PostAsJsonAsync("hrapi/mark-attendance", attendance);
        return RedirectToAction(nameof(Attendance));
    }

    [HttpGet]
    public async Task<IActionResult> GeneratePayroll() 
    {
        var staffList = await _httpClient.GetFromJsonAsync<List<StaffLookupViewModel>>("hrapi/staff-lookup") ?? new();
        ViewBag.StaffList = new SelectList(staffList, "Id", "Name");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> GeneratePayroll(int staffId, int month, int year, decimal basicSalary, decimal allowances, decimal deductions)
    {
        await _httpClient.PostAsync($"hrapi/generate-payroll?staffId={staffId}&month={month}&year={year}&basicSalary={basicSalary}&allowances={allowances}&deductions={deductions}", null);
        TempData["Success"] = "Payroll generated successfully!";
        return RedirectToAction(nameof(PayrollList));
    }

    public async Task<IActionResult> PayrollList()
    {
        var payrolls = await _httpClient.GetFromJsonAsync<List<StaffPayroll>>("hrapi/payrolls") ?? new();
        return View(payrolls);
    }
}