using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PADAYON.Controllers;

[Authorize]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        if (User.IsInRole("Registrar")) return RedirectToAction("Index", "Registrar");
        if (User.IsInRole("Student")) return RedirectToAction("Index", "Student");

        // Logged in but has no role
        return View();
    }
}