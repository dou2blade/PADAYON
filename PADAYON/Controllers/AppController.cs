using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using PADAYON.Models;

namespace PADAYON.Controllers;

public class AccountController(
    SignInManager<AppUser> signInManager,
    UserManager<AppUser> userManager) : Controller
{
    [AllowAnonymous]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Login(LoginViewModel model) => SignInAsync(model, "Student", "Dashboard");

    [AllowAnonymous]
    public IActionResult AdminLogin() => View(new LoginViewModel());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> AdminLogin(LoginViewModel model) => SignInAsync(model, "Admin,Registrar", "RegistrarDashboard");

    [Authorize]
    public IActionResult Profile() => View();

    [Authorize]
    public IActionResult AccessDenied() => StatusCode(StatusCodes.Status403Forbidden);

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    private async Task<IActionResult> SignInAsync(LoginViewModel model, string requiredRole, string destination)
    {
        if (!ModelState.IsValid)
        {
            return View(requiredRole == "Student" ? "Login" : "AdminLogin", model);
        }

        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        var result = user is null
            ? Microsoft.AspNetCore.Identity.SignInResult.Failed
            : await signInManager.PasswordSignInAsync(user, model.Password, isPersistent: false, lockoutOnFailure: false);

        var hasRequiredRole = false;
        if (user is not null)
        {
            foreach (var role in requiredRole.Split(','))
            {
                if (await userManager.IsInRoleAsync(user, role))
                {
                    hasRequiredRole = true;
                    break;
                }
            }
        }
        if (user is null || !result.Succeeded || !hasRequiredRole)
        {
            if (user is not null && result.Succeeded)
            {
                await signInManager.SignOutAsync();
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password for this sign-in page.");
            return View(requiredRole == "Student" ? "Login" : "AdminLogin", model);
        }

        return RedirectToAction(destination, "Home");
    }
}

public class CurriculumController : Controller
{
    [Authorize]
    public IActionResult MyMaps() => RedirectToAction(nameof(Builder));

    [Authorize]
    public IActionResult Builder() => View();

    [Authorize(Roles = "Student")]
    public IActionResult Enrollment() => View();

    [Authorize(Roles = "Student")]
    public IActionResult Subjects() => View();
}

public class SupportController : Controller
{
    [Authorize(Roles = "Student")]
    public IActionResult Tickets() => RedirectToAction(nameof(AccountController.Profile), "Account");

    [Authorize(Roles = "Admin,Registrar")]
    public IActionResult Archive() => RedirectToAction(nameof(HomeController.Archive), "Home");
}