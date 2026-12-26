using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PADAYON.Models;

namespace PADAYON.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [Authorize(Roles = "Student")]
    public IActionResult Dashboard() => View();

    [Authorize(Roles = "Admin,Registrar")]
    public IActionResult RegistrarDashboard() => View();

    [Authorize(Roles = "Admin,Registrar")]
    public IActionResult StudentRecord() => View();

    [Authorize(Roles = "Admin,Registrar")]
    public IActionResult Archive() => View();

    [Authorize]
    public IActionResult About() => View();

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
