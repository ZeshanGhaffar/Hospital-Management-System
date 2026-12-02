using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.BloodBank;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

public class BloodBankController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public BloodBankController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var resp = await client.GetAsync("BloodBankApi/dashboard");

        if (!resp.IsSuccessStatusCode)
            return View(new BloodBankDashboardVM());

        var vm = await resp.Content.ReadFromJsonAsync<BloodBankDashboardVM>() ?? new BloodBankDashboardVM();
        return View(vm);
    }

    [Authorize(Roles = "Admin,Nurse,Receptionist")]
    [HttpGet]
    public IActionResult RegisterDonor() => View(new BloodDonorVM());

    [Authorize(Roles = "Admin,Nurse,Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterDonor(BloodDonorVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsJsonAsync("BloodBankApi/register-donor", model);
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to register blood donor.");
            return View(model);
        }

        TempData["Success"] = "Blood donor registered successfully!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Nurse")]
    [HttpGet]
    public async Task<IActionResult> AddBloodBag()
    {
        var client = _httpClientFactory.CreateClient("API");
        var vm = await PopulateBagDropdownsAsync(client, new BloodBagVM());
        return View(vm);
    }

    [Authorize(Roles = "Admin,Nurse")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBloodBag(BloodBagVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsJsonAsync("BloodBankApi/add-bag", model);
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to add blood bag to inventory.");
            var vm = await PopulateBagDropdownsAsync(client, model);
            return View(vm);
        }

        TempData["Success"] = "Blood bag added to inventory!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> CreateRequest()
    {
        var client = _httpClientFactory.CreateClient("API");
        var vm = await PopulateRequestDropdownsAsync(client, new BloodIssueRequestVM());
        return View(vm);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRequest(BloodIssueRequestVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsJsonAsync("BloodBankApi/issue-request", model);
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to create blood request.");
            var vm = await PopulateRequestDropdownsAsync(client, model);
            return View(vm);
        }

        TempData["Success"] = "Blood cross-match request submitted!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssueBag(int requestId, int bagId)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsync($"BloodBankApi/cross-match-issue?requestId={requestId}&bagId={bagId}", null);
        var result = await resp.Content.ReadFromJsonAsync<ActionResultMessage>();

        if (!resp.IsSuccessStatusCode)
            TempData["Error"] = result?.Message ?? "Cross-match failed.";
        else
            TempData["Success"] = result?.Message ?? "Blood bag issued.";

        return RedirectToAction(nameof(Index));
    }

    private void AttachUserHeader(HttpClient client)
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());
    }

    private async Task<BloodBagVM> PopulateBagDropdownsAsync(HttpClient client, BloodBagVM vm)
    {
        var resp = await client.GetAsync("BloodBankApi/dashboard");
        if (resp.IsSuccessStatusCode)
        {
            var dash = await resp.Content.ReadFromJsonAsync<BloodBankDashboardVM>();
            vm.DonorsList = dash?.Donors.Where(d => d.IsEligible).Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.FullName} ({d.BloodGroup} - {d.DonorCode})"
            }) ?? Enumerable.Empty<SelectListItem>();
        }
        return vm;
    }

    private async Task<BloodIssueRequestVM> PopulateRequestDropdownsAsync(HttpClient client, BloodIssueRequestVM vm)
    {
        var patResp = await client.GetAsync("Patient/get");
        if (patResp.IsSuccessStatusCode)
        {
            var patients = await patResp.Content.ReadFromJsonAsync<List<Patient>>() ?? new();
            vm.PatientsList = patients.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.PName} (MRN: {p.MRN})"
            });
        }

        var docResp = await client.GetAsync("Doctor/get");
        if (docResp.IsSuccessStatusCode)
        {
            var doctors = await docResp.Content.ReadFromJsonAsync<List<Doctor>>() ?? new();
            vm.DoctorsList = doctors.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"Dr. {d.Name}"
            });
        }

        var dashResp = await client.GetAsync("BloodBankApi/dashboard");
        if (dashResp.IsSuccessStatusCode)
        {
            var dash = await dashResp.Content.ReadFromJsonAsync<BloodBankDashboardVM>();
            vm.AvailableBagsList = dash?.InventoryBags
                .Where(b => b.Status == "Available")
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.BagNumber} | {b.BloodGroup} | {b.ComponentType}"
                }) ?? Enumerable.Empty<SelectListItem>();
        }

        return vm;
    }

    private sealed class ActionResultMessage
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}