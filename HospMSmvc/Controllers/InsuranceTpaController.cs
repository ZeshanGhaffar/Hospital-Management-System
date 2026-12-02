using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.Insurance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospMSmvc.Controllers;

public class InsuranceTpaController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public InsuranceTpaController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("API");
        var resp = await client.GetAsync("InsuranceTpaApi/dashboard");

        if (!resp.IsSuccessStatusCode)
            return View(new InsuranceDashboardVM());

        var vm = await resp.Content.ReadFromJsonAsync<InsuranceDashboardVM>() ?? new InsuranceDashboardVM();
        return View(vm);
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpGet]
    public IActionResult CreatePanel() => View(new InsurancePanelVM());

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePanel(InsurancePanelVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsJsonAsync("InsuranceTpaApi/panels", model);
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to save Insurance / Corporate Panel.");
            return View(model);
        }

        TempData["Success"] = "Panel registered successfully!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Receptionist,Nurse")]
    [HttpGet]
    public async Task<IActionResult> EnrollPolicy()
    {
        var client = _httpClientFactory.CreateClient("API");
        var vm = await PopulatePolicyDropdownsAsync(client, new PatientPolicyVM());
        return View(vm);
    }

    [Authorize(Roles = "Admin,Receptionist,Nurse")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnrollPolicy(PatientPolicyVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsJsonAsync("InsuranceTpaApi/policies", model);
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to enroll patient policy.");
            var vm = await PopulatePolicyDropdownsAsync(client, model);
            return View(vm);
        }

        TempData["Success"] = "Patient policy added for verification!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPolicy(int policyId, string status)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsync($"InsuranceTpaApi/policies/{policyId}/verify?status={Uri.EscapeDataString(status)}", null);
        var result = await resp.Content.ReadFromJsonAsync<ApiResponse>();

        if (!resp.IsSuccessStatusCode)
            TempData["Error"] = result?.Message ?? "Policy verification failed.";
        else
            TempData["Success"] = result?.Message ?? "Policy status updated.";

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Doctor,Receptionist,Nurse")]
    [HttpGet]
    public async Task<IActionResult> CreatePreAuth()
    {
        var client = _httpClientFactory.CreateClient("API");
        var vm = await PopulateClaimDropdownsAsync(client, new InsuranceClaimVM());
        return View(vm);
    }

    [Authorize(Roles = "Admin,Doctor,Receptionist,Nurse")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePreAuth(InsuranceClaimVM model)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var resp = await client.PostAsJsonAsync("InsuranceTpaApi/claims/preauth", model);
        var result = await resp.Content.ReadFromJsonAsync<ApiResponse>();

        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", result?.Message ?? "Failed to submit Pre-Authorization.");
            var vm = await PopulateClaimDropdownsAsync(client, model);
            return View(vm);
        }

        TempData["Success"] = result?.Message ?? "Pre-Auth submitted!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessDecision(int claimId, string decision, decimal approvedAmount, string? remarks)
    {
        var client = _httpClientFactory.CreateClient("API");
        AttachUserHeader(client);

        var url = $"InsuranceTpaApi/claims/{claimId}/decision?decision={Uri.EscapeDataString(decision)}&approvedAmount={approvedAmount}&remarks={Uri.EscapeDataString(remarks ?? string.Empty)}";
        var resp = await client.PostAsync(url, null);
        var result = await resp.Content.ReadFromJsonAsync<ApiResponse>();

        if (!resp.IsSuccessStatusCode)
            TempData["Error"] = result?.Message ?? "Claim decision failed.";
        else
            TempData["Success"] = result?.Message ?? "Claim updated.";

        return RedirectToAction(nameof(Index));
    }

    private void AttachUserHeader(HttpClient client)
    {
        var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
        client.DefaultRequestHeaders.Remove("UserId");
        client.DefaultRequestHeaders.Add("UserId", userId.ToString());
    }

    private async Task<PatientPolicyVM> PopulatePolicyDropdownsAsync(HttpClient client, PatientPolicyVM vm)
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

        var dashResp = await client.GetAsync("InsuranceTpaApi/dashboard");
        if (dashResp.IsSuccessStatusCode)
        {
            var dash = await dashResp.Content.ReadFromJsonAsync<InsuranceDashboardVM>();
            vm.PanelsList = dash?.Panels.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.PanelName} ({p.PanelType} - {p.DefaultCoveragePercent}%)"
            }) ?? Enumerable.Empty<SelectListItem>();
        }

        return vm;
    }

    private async Task<InsuranceClaimVM> PopulateClaimDropdownsAsync(HttpClient client, InsuranceClaimVM vm)
    {
        var dashResp = await client.GetAsync("InsuranceTpaApi/dashboard");
        if (dashResp.IsSuccessStatusCode)
        {
            var dash = await dashResp.Content.ReadFromJsonAsync<InsuranceDashboardVM>();
            vm.VerifiedPoliciesList = dash?.Policies
                .Where(p => p.VerificationStatus == "Verified" && p.AvailableLimit > 0)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.PatientName} | {p.PanelName} | Card: {p.CardNumber} (Limit: {p.AvailableLimit:N0})"
                }) ?? Enumerable.Empty<SelectListItem>();
        }

        return vm;
    }

    private sealed class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}