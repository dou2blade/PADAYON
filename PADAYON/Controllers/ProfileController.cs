using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Controllers;

[Authorize]
public class ProfileController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : Controller
{
    private bool IsStaff => User.IsInRole("Admin") || User.IsInRole("Registrar");

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == user.Id);

        var model = profile == null ? new ProfileViewModel() : FromEntity(profile);
        Prepare(model, user, profile);
        model.StartInEditMode = profile == null;   // first visit opens in edit mode
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ProfileViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var isStaff = IsStaff;
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);

        ValidateByRole(model, isStaff);

        // Friendly duplicate check (the unique index is the final guard)
        if (isStaff && !string.IsNullOrWhiteSpace(model.EmployeeNumber))
        {
            var number = model.EmployeeNumber.Trim().ToUpperInvariant();
            if (await db.UserProfiles.AnyAsync(p => p.EmployeeNumber == number && p.UserId != user.Id))
                ModelState.AddModelError(nameof(model.EmployeeNumber), "This employee number is already registered.");
        }
        if (!isStaff && !string.IsNullOrWhiteSpace(model.StudentNumber))
        {
            var number = model.StudentNumber.Trim().ToUpperInvariant();
            if (await db.UserProfiles.AnyAsync(p => p.StudentNumber == number && p.UserId != user.Id))
                ModelState.AddModelError(nameof(model.StudentNumber), "This student number is already registered.");
        }

        if (!ModelState.IsValid)
        {
            Prepare(model, user, profile);
            model.StartInEditMode = true;
            return View("Index", model);
        }

        var isNew = profile == null;
        if (profile == null)
        {
            profile = new UserProfile { UserId = user.Id };
            db.UserProfiles.Add(profile);
        }

        profile.LastName = model.LastName.Trim();
        profile.FirstName = model.FirstName.Trim();
        profile.MiddleName = string.IsNullOrWhiteSpace(model.MiddleName) ? null : model.MiddleName.Trim();
        profile.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : "+63" + model.PhoneNumber.Trim();

        // Only the fields that belong to the user's role are saved
        if (isStaff)
        {
            profile.EmployeeNumber = model.EmployeeNumber!.Trim().ToUpperInvariant();
        }
        else
        {
            profile.StudentNumber = model.StudentNumber!.Trim().ToUpperInvariant();
            profile.Campus = model.Campus;
            profile.College = model.College;
            profile.Program = model.Program;
            profile.YearLevel = model.YearLevel == ProfileOptions.OtherYear
                ? model.OtherYearLevel!.Trim()
                : model.YearLevel;
        }

        profile.UpdatedAt = DateTime.UtcNow;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Your profile could not be saved. The number you entered may already be in use.");
            Prepare(model, user, isNew ? null : profile);
            model.StartInEditMode = true;
            return View("Index", model);
        }

        TempData["Message"] = "Your profile was saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount(string? password)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (string.IsNullOrEmpty(password) || !await userManager.CheckPasswordAsync(user, password))
        {
            TempData["Error"] = "Incorrect password. Your account was not deleted.";
            return RedirectToAction(nameof(Index));
        }

        if (User.IsInRole("Admin"))
        {
            var admins = await userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                TempData["Error"] = "You are the only Admin, so your account can't be deleted. Make another account an Admin first.";
                return RedirectToAction(nameof(Index));
            }
        }

        try
        {
            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                TempData["Error"] = "Your account could not be deleted.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Your account can't be deleted because other records are linked to it. Please contact your registrar.";
            return RedirectToAction(nameof(Index));
        }

        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private void ValidateByRole(ProfileViewModel m, bool isStaff)
    {
        if (isStaff)
        {
            if (string.IsNullOrWhiteSpace(m.EmployeeNumber))
                ModelState.AddModelError(nameof(m.EmployeeNumber), "Please enter your PUP employee number.");
            return;
        }

        if (string.IsNullOrWhiteSpace(m.StudentNumber))
            ModelState.AddModelError(nameof(m.StudentNumber), "Please enter your student number.");

        if (string.IsNullOrWhiteSpace(m.Campus) || !ProfileOptions.Campuses.Contains(m.Campus))
            ModelState.AddModelError(nameof(m.Campus), "Please select a campus.");

        if (string.IsNullOrWhiteSpace(m.College) || !ProfileOptions.Colleges.Contains(m.College))
            ModelState.AddModelError(nameof(m.College), "Please select a college.");

        if (string.IsNullOrWhiteSpace(m.Program) || !ProfileOptions.Programs.Contains(m.Program))
            ModelState.AddModelError(nameof(m.Program), "Please select a program.");

        if (string.IsNullOrWhiteSpace(m.YearLevel) || !ProfileOptions.YearLevelChoices.Contains(m.YearLevel))
            ModelState.AddModelError(nameof(m.YearLevel), "Please select a year level.");
        else if (m.YearLevel == ProfileOptions.OtherYear && string.IsNullOrWhiteSpace(m.OtherYearLevel))
            ModelState.AddModelError(nameof(m.OtherYearLevel), "Please specify your year level.");
    }

    // Values the server decides, never the form
    private void Prepare(ProfileViewModel model, ApplicationUser user, UserProfile? profile)
    {
        model.Email = user.Email;
        model.IsStudent = !IsStaff;
        model.HasProfile = profile != null;
        model.UpdatedAt = profile?.UpdatedAt.ToLocalTime();
    }

    private static ProfileViewModel FromEntity(UserProfile p)
    {
        var model = new ProfileViewModel
        {
            LastName = p.LastName,
            FirstName = p.FirstName,
            MiddleName = p.MiddleName,
            StudentNumber = p.StudentNumber,
            EmployeeNumber = p.EmployeeNumber,
            Campus = p.Campus,
            College = p.College,
            Program = p.Program,
            PhoneNumber = p.PhoneNumber?.Replace("+63", "")
        };

        if (!string.IsNullOrEmpty(p.YearLevel))
        {
            if (ProfileOptions.YearLevels.Contains(p.YearLevel))
            {
                model.YearLevel = p.YearLevel;
            }
            else
            {
                model.YearLevel = ProfileOptions.OtherYear;
                model.OtherYearLevel = p.YearLevel;
            }
        }

        return model;
    }
}