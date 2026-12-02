using HospMSmvc.DTO;
//using Hospital.Shared.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospMSmvc.Controllers;


public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Register(Register register)
    {
        if (!ModelState.IsValid)
            return View(register);

        if (register.Password != register.ConfirmPassword)
        {
            ModelState.AddModelError("", "Passwords do not match");
            return View(register);
        }
        var client = _httpClientFactory.CreateClient("API");
        var response = await client.PostAsJsonAsync("Auth/register", register);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }

        var error = await response.Content.ReadAsStringAsync();
        ModelState.AddModelError("", string.IsNullOrWhiteSpace(error) ? "Registration failed" : error);

        return View(register);
    }


    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest login)
    {
        var client = _httpClientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync("Auth/login", login);

        if (!response.IsSuccessStatusCode)
        {
            var errBody = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API {(int)response.StatusCode}: {errBody}");
            return View(login);
        }

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>(
    new System.Text.Json.JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true   
    });


        if (result == null || string.IsNullOrEmpty(result.Token))
        {
            ModelState.AddModelError("", "Token missing in API response.");
            return View(login);
        }


        // ✅ Session mein save kar
        //    HttpContext.Session.SetString("JWToken", result.Token);
        //    HttpContext.Session.SetInt32("StaffId", result.StaffId);
        //    HttpContext.Session.SetString("Role", result.Role);
        //    HttpContext.Session.SetString("Designation", result.Designation);  
        //    HttpContext.Session.SetString("JWToken", result.Token);
        //    HttpContext.Session.SetInt32("DoctorId", result.DoctorId);
        //    HttpContext.Session.SetInt32("UserId", result.Id);

        //    // 🟢 Agar user Patient hai toh PatientId session mein set karein
        //    if (result.PatientId.HasValue)
        //    {
        //        HttpContext.Session.SetInt32("PatientId", result.PatientId.Value);
        //    }

        //    var claims = new List<Claim>
        //{
        //    new Claim(ClaimTypes.Name, login.UserLoginName),
        //    new Claim(ClaimTypes.Role, result.Role),
        //    new Claim("Designation", result.Designation),  // ✅
        //    new Claim("StaffId", result.StaffId.ToString())
        //};

        //    var identity = new ClaimsIdentity(claims, "Cookies");
        //    var principal = new ClaimsPrincipal(identity);

        //    var authProperties = new AuthenticationProperties
        //    {
        //        IsPersistent = true,
        //        ExpiresUtc = DateTime.UtcNow.AddHours(2)
        //    };

        //    await HttpContext.SignInAsync("Cookies", principal, authProperties);  //new add  authProperties



        //    //new
        //    //redirect aur authorization Role se

        //    return result.Role switch
        //    {
        //        "Admin" => RedirectToAction("Index", "Home"),
        //        "Doctor" => RedirectToAction("Dashboard", "Doctor"),
        //        "Nurse" => RedirectToAction("Index", "Nurse"),
        //        "Receptionist" => RedirectToAction("Index", "Appointment"),
        //        _ => RedirectToAction("Index", "Home")
        //    };


        // ✅ Session mein save karo
        HttpContext.Session.SetString("JWToken", result.Token);
        HttpContext.Session.SetInt32("StaffId", result.StaffId );
        HttpContext.Session.SetString("Role", result.Role ?? "");
        HttpContext.Session.SetString("Designation", result.Designation ?? "");
        HttpContext.Session.SetInt32("DoctorId", result.DoctorId);
        HttpContext.Session.SetInt32("UserId", result.Id);

        //  Agar user Patient hai toh PatientId session mein set karein
        if (result.PatientId.HasValue)
        {
            HttpContext.Session.SetInt32("PatientId", result.PatientId.Value);
        }

        var claims = new List<Claim>
{
    new Claim(ClaimTypes.Name, login.UserLoginName),
    new Claim(ClaimTypes.Role, result.Role),
    new Claim("Designation", result.Designation ?? ""),
    new Claim("StaffId", result.StaffId.ToString() ?? "")
};

        // Agar PatientId hai toh claim mein bhi daal sakte hain
        if (result.PatientId.HasValue)
        {
            claims.Add(new Claim("PatientId", result.PatientId.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, "Cookies");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync("Cookies", principal, new AuthenticationProperties { IsPersistent = true });

        // Role-based redirection
        return result.Role switch
        {
            "Admin" => RedirectToAction("Index", "Home"),
            "Doctor" => RedirectToAction("Dashboard", "Doctor"),
            "Nurse" => RedirectToAction("Index", "Nurse"),
            "Receptionist" => RedirectToAction("Index", "Appointment"),
            "Patient" => RedirectToAction("Dashboard", "PatientPortal"), //  Patient ke liye direct portal redirection
            _ => RedirectToAction("Index", "Home")
        };
    }

    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();

        await HttpContext.SignOutAsync("Cookies");

        return RedirectToAction("Login", "Account");
    }


    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
