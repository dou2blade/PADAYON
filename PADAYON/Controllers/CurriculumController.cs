using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PADAYON.Controllers;

public class CurriculumController : Controller
{
    [Authorize]
    public IActionResult MyMaps()
    {
        return RedirectToAction(nameof(Builder));
    }

    [Authorize]
    public IActionResult Builder()
    {
        return View();
    }

    [Authorize(Roles = "Student")]
    public IActionResult Enrollment()
    {
        return View();
    }

    [Authorize(Roles = "Student")]
    public IActionResult Subjects()
    {
        return View();
    }
}