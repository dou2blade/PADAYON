using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Controllers;

[Authorize]
public class EnrollmentSettingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EnrollmentSettingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Current()
    {
        var settings = await _context.EnrollmentSettings
            .FirstOrDefaultAsync(s => s.Id == 1);

        if (settings == null)
        {
            settings = new EnrollmentSettings
            {
                CurrentSemester = "1st Semester",
                CurrentSchoolYear = "2026-2027",
                EnrollmentOpen = false
            };

            _context.EnrollmentSettings.Add(settings);
            await _context.SaveChangesAsync();
        }

        return Json(settings);
    }

    [HttpPost]
    [Authorize(Roles = "Registrar,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTerm(
        [FromBody] UpdateEnrollmentTermRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var settings = await _context.EnrollmentSettings
            .FirstOrDefaultAsync(s => s.Id == 1);

        if (settings == null)
        {
            settings = new EnrollmentSettings();
            _context.EnrollmentSettings.Add(settings);
        }

        settings.CurrentSemester = request.Semester;
        settings.CurrentSchoolYear = request.AcademicYear;

        await _context.SaveChangesAsync();

        return Json(settings);
    }

    [HttpPost]
    [Authorize(Roles = "Registrar,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetEnrollment(
        [FromBody] SetEnrollmentRequest request)
    {
        var settings = await _context.EnrollmentSettings
            .FirstOrDefaultAsync(s => s.Id == 1);

        if (settings == null)
        {
            settings = new EnrollmentSettings();
            _context.EnrollmentSettings.Add(settings);
        }

        settings.EnrollmentOpen = request.IsOpen;

        await _context.SaveChangesAsync();

        return Json(settings);
    }
}

public class UpdateEnrollmentTermRequest
{
    public string Semester { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
}

public class SetEnrollmentRequest
{
    public bool IsOpen { get; set; }
}
