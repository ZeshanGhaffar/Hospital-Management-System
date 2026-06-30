    using HospMSmvc.ViewModels;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Diagnostics;

namespace HospMSmvc.Controllers;

public class HomeController : Controller
{
    [Authorize]
    public IActionResult Index()
    {
        var token = HttpContext.Session.GetString("JWToken");

        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login", "Account");
        }
        return View();
    }
}
