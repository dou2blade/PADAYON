using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Models;

namespace PADAYON.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(UserManager<ApplicationUser> userManager) : Controller
{
    private static readonly string[] ValidRoles = { "Student", "Registrar", "Admin" };

    private static bool IsDisabled(ApplicationUser u) =>
        u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.UtcNow.AddYears(50);

    public async Task<IActionResult> Index()
    {
        var users = await userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var list = new List<UserRoleViewModel>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            list.Add(new UserRoleViewModel
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? "None",
                IsDisabled = IsDisabled(user)
            });
        }

        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        if (!ValidRoles.Contains(role)) return BadRequest();

        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot change your own role.";
            return RedirectToAction(nameof(Index));
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, currentRoles);
        await userManager.AddToRoleAsync(user, role);

        TempData["Message"] = $"{user.Email} is now {role}.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleDisabled(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot disable your own account.";
            return RedirectToAction(nameof(Index));
        }

        if (IsDisabled(user))
        {
            await userManager.SetLockoutEndDateAsync(user, null);
            await userManager.ResetAccessFailedCountAsync(user);
            TempData["Message"] = $"{user.Email} has been enabled.";
        }
        else
        {
            await userManager.SetLockoutEnabledAsync(user, true);
            await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            await userManager.UpdateSecurityStampAsync(user);
            TempData["Message"] = $"{user.Email} has been disabled.";
        }

        return RedirectToAction(nameof(Index));
    }
}