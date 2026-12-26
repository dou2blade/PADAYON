using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PADAYON.Models;
using Microsoft.AspNetCore.Authorization;

namespace PADAYON.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [Authorize(Roles = "Student")]
    public IActionResult Dashboard()
    {
        return View();
    }

    [Authorize(Roles = "Registrar,Admin")]
    public IActionResult RegistrarDashboard()
    {
        return View();
    }

    [Authorize(Roles = "Registrar,Admin")]
    public IActionResult StudentRecord()
    {
        return View();
    }

    [Authorize]
    public IActionResult About()
    {
        return View();
    }

    [Authorize(Roles = "Registrar,Admin")]
    public IActionResult Archive()
    {
        return View();
    }
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
