using Microsoft.AspNetCore.Mvc;

namespace PadayonMock.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login() => View();         // Student Login
        public IActionResult AdminLogin() => View();    // Registrar / Admin Login
        public IActionResult Register() => View();      // Student Registration
        public IActionResult Profile() => View();
    }

    public class HomeController : Controller
    {
        public IActionResult Dashboard() => View();          // Student Dashboard
        public IActionResult RegistrarDashboard() => View(); // Registrar / Admin Dashboard
        public IActionResult About() => View();
    }

    public class CurriculumController : Controller
    {
        public IActionResult MyMaps() => View(); // Student-only
        public IActionResult Builder(string? id) // Student-only
        {
            ViewBag.MapId = id;
            return View();
        }
    }
}