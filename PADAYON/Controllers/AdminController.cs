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
                Role = roles.FirstOrDefault() ?? "None"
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
}