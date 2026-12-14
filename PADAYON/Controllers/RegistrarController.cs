using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PADAYON.Controllers;

[Authorize(Roles = "Registrar")]
public class RegistrarController : Controller
{
    public IActionResult Index() => View();
}