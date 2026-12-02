using Hospital.Shared.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;

namespace HospMSmvc.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var token = HttpContext.Session.GetString("JWToken");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login", "Account");
        }

        int todayOpdCount = 0;
        int pendingChargesCount = 0;
        decimal grossChargesToday = 0m;
        decimal insuranceAdjustedToday = 0m;
        decimal netBilledToday = 0m;
        List<ChargeCaptureDTO> recentCharges = new();

        try
        {
            var client = _httpClientFactory.CreateClient("API");
            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // 1. Today's OPD Visits via api/Appointment/get
            try
            {
                var apptsResp = await client.GetAsync("api/Appointment/get");
                if (apptsResp.IsSuccessStatusCode)
                {
                    var json = await apptsResp.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        int count = 0;
                        foreach (var appt in doc.RootElement.EnumerateArray())
                        {
                            if (IsTodayAppointment(appt))
                                count++;
                        }
                        todayOpdCount = count;
                    }
                }
            }
            catch
            {
                // Keep todayOpdCount = 0 if endpoint fails
            }

            // 2. Pending Charge Queue
            var pendingResp = await client.GetAsync("ChargeCaptureApi/pending");
            if (pendingResp.IsSuccessStatusCode)
            {
                var pendingList = await pendingResp.Content.ReadFromJsonAsync<List<ChargeCaptureDTO>>() ?? new();
                pendingChargesCount = pendingList.Count;
                recentCharges.AddRange(pendingList.Take(4));
            }

            // 3. Billing History & Daily Totals
            var historyResp = await client.GetAsync("ChargeCaptureApi/history");
            if (historyResp.IsSuccessStatusCode)
            {
                var historyList = await historyResp.Content.ReadFromJsonAsync<List<ChargeCaptureDTO>>() ?? new();
                recentCharges.AddRange(historyList.Take(4));

                var todayHistory = historyList
                    .Where(x => x.CreatedAt.Date == DateTime.Today)
                    .ToList();

                var sourceForTotals = todayHistory.Any() ? todayHistory : historyList;

                insuranceAdjustedToday = sourceForTotals.Sum(x => GetEffectiveInsuranceAdjustment(x));
                netBilledToday = sourceForTotals.Sum(x => GetEffectiveNetPayable(x));
                grossChargesToday = sourceForTotals.Sum(x => x.TotalAmount + GetEffectiveInsuranceAdjustment(x));
            }
        }
        catch
        {
            // Keep safe defaults if API is temporarily unreachable
        }

        ViewBag.TodayOpdCount = todayOpdCount;
        ViewBag.PendingChargesCount = pendingChargesCount;
        ViewBag.GrossChargesToday = grossChargesToday;
        ViewBag.InsuranceAdjustedToday = insuranceAdjustedToday;
        ViewBag.NetBilledToday = netBilledToday;
        ViewBag.RecentCharges = recentCharges.OrderByDescending(x => x.CreatedAt).Take(6).ToList();

        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }

    private static bool IsTodayAppointment(JsonElement appt)
    {
        string[] dateFields = { "appointmentDate", "AppointmentDate", "visitDate", "VisitDate", "date", "Date", "createdAt", "CreatedAt" };

        foreach (var field in dateFields)
        {
            if (appt.TryGetProperty(field, out var prop) && prop.ValueKind == JsonValueKind.String)
            {
                if (DateTime.TryParse(prop.GetString(), out var dt) && dt.Date == DateTime.Today)
                    return true;
            }
        }

        return false;
    }

    private static decimal GetEffectiveInsuranceAdjustment(ChargeCaptureDTO item)
    {
        if (item.InsuranceApprovedAmount > 0m)
            return item.InsuranceApprovedAmount;

        if (item.Items != null && item.Items.Any())
        {
            var itemAdjustments = item.Items
                .Where(i => string.Equals(i.ItemType, "InsuranceAdjustment", StringComparison.OrdinalIgnoreCase))
                .Sum(i => Math.Abs(i.TotalPrice));

            if (itemAdjustments > 0m)
                return itemAdjustments;
        }

        return 0m;
    }

    private static decimal GetEffectiveNetPayable(ChargeCaptureDTO item)
    {
        if (item.NetPatientPayableAmount > 0m)
            return item.NetPatientPayableAmount;

        return Math.Max(0m, item.TotalAmount);
    }

    private sealed class AppointmentDateCheckDTO
    {
        public DateTime? AppointmentDate { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}







//public class HomeController : Controller
//{
//    [Authorize]
//    public IActionResult Index()
//    {
//        var token = HttpContext.Session.GetString("JWToken");

//        if (string.IsNullOrEmpty(token))
//        {
//            return RedirectToAction("Login", "Account");
//        }
//        return View();
//    }
//}
