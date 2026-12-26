using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PADAYON.Models;
using Microsoft.AspNetCore.Authorization;

namespace PADAYON.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null || !await _userManager.IsInRoleAsync(user, "Student"))
        {
            ViewBag.Error = "Invalid student email or password.";
            return View();
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, password, false, false);

        if (!result.Succeeded)
        {
            ViewBag.Error = "Invalid student email or password.";
            return View();
        }

        return RedirectToAction("Dashboard", "Home");
    }

    [HttpGet]
    public IActionResult AdminLogin()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdminLogin(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
        {
            ViewBag.Error = "Invalid staff email or password.";
            return View();
        }

        var isRegistrar = await _userManager.IsInRoleAsync(user, "Registrar");
        var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

        if (!isRegistrar && !isAdmin)
        {
            ViewBag.Error = "Invalid staff email or password.";
            return View();
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, password, false, false);

        if (!result.Succeeded)
        {
            ViewBag.Error = "Invalid staff email or password.";
            return View();
        }

        return RedirectToAction("RegistrarDashboard", "Home");
    }

    [Authorize]
    [HttpGet]
    public IActionResult Profile()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}