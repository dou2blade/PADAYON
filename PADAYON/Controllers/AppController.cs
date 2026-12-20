using Microsoft.AspNetCore.Mvc;

namespace Padayon.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login() => View();
        public IActionResult AdminLogin() => View();
        public IActionResult Profile() => View();
    }

    public class HomeController : Controller
    {
        public IActionResult Dashboard() => View();
        public IActionResult RegistrarDashboard() => View();
        public IActionResult StudentRecord() => View();
        public IActionResult About() => View();
    }

    public class CurriculumController : Controller
    {
        public IActionResult MyMaps() => RedirectToAction(nameof(Builder));
        public IActionResult Builder() => View();
        public IActionResult Enrollment() => View();
        public IActionResult Subjects() => View();
    }

    public class SupportController : Controller
    {
        public IActionResult Tickets() => View();
        public IActionResult Archive() => View();
    }
}