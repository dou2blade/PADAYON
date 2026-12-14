using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PADAYON.Controllers;

[Authorize]
public class DashboardController : Controller
{
    public IActionResult Index() => View();
}