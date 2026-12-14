using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PADAYON.Controllers;

[Authorize(Roles = "Student")]
public class StudentController : Controller
{
    public IActionResult Index() => View();
}