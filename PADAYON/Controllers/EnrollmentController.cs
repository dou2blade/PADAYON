
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;
using PADAYON.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PADAYON.Controllers;

public class EnrollmentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CourseEligibilityService _eligibilityService;

    public EnrollmentController(
        ApplicationDbContext context,
        CourseEligibilityService eligibilityService)
    {
        _context = context;
        _eligibilityService = eligibilityService;
    }

    public async Task<IActionResult> Index()
    {
        var enrollments = await _context.Enrollments
            .OrderBy(e => e.StudentID)
            .ThenBy(e => e.OfferingID)
            .ToListAsync();

        return View(enrollments);
    }


    private async Task PopulateOfferings()
    {
        var offerings = await (
            from offering in _context.CourseOfferings
            join course in _context.Courses
                on new { offering.ProgramCode, offering.CourseCode }
                equals new { course.ProgramCode, course.CourseCode }
            where offering.AvailabilityStatus == "Available"
                && (offering.ProgramCode == "BSCS" ||
                    offering.ProgramCode == "BSIT")
            orderby offering.AcademicYear,
                    offering.Semester,
                    offering.ProgramCode,
                    offering.CourseCode
            select new SelectListItem
            {
                Value = offering.OfferingID.ToString(),
                Text = $"{offering.ProgramCode} - {offering.CourseCode} - " +
                    $"{course.Title} ({offering.AcademicYear}, " +
                    $"{offering.Semester})"
            }
        ).ToListAsync();

        ViewBag.Offerings = offerings;
    }

    public async Task<IActionResult> Create()
    {
        await PopulateOfferings();
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string studentID, int offeringID)
    {
        if (string.IsNullOrWhiteSpace(studentID) ||
            !System.Text.RegularExpressions.Regex.IsMatch(
                studentID,
                @"^\d{4}-\d{5}-[A-Z]{2}-\d$"))
        {
            ModelState.AddModelError(
                "StudentID",
                "Please enter a valid Student ID."
            );
        }

        if (offeringID <= 0)
        {
            ModelState.AddModelError(
                "OfferingID",
                "Please select a valid course offering."
            );
        }

        if (!ModelState.IsValid)
        {
            await PopulateOfferings();
            return View();
        }

        // Retrieve the selected course offering.
        var offering = await _context.CourseOfferings
            .FirstOrDefaultAsync(o => o.OfferingID == offeringID);

        if (offering == null ||
            (offering.ProgramCode != "BSCS" &&
            offering.ProgramCode != "BSIT"))
        {
            ModelState.AddModelError(
                "OfferingID",
                "The selected course offering does not exist."
            );
        }
        else if (offering.AvailabilityStatus != "Available")
        {
            ModelState.AddModelError(
                "OfferingID",
                "This course is currently unavailable."
            );
        }
        else
        {
            // Check academic eligibility.
            var isEligible = await _eligibilityService.IsEligibleAsync(
                studentID,
                offering.ProgramCode,
                offering.CourseCode
            );

            if (!isEligible)
            {
                ModelState.AddModelError(
                    "OfferingID",
                    "The student is not eligible to enroll in this course."
                );
            }

            // Prevent duplicate enrollment.
            var alreadyEnrolled = await _context.Enrollments.AnyAsync(e =>
                e.StudentID == studentID &&
                e.OfferingID == offeringID);

            if (alreadyEnrolled)
            {
                ModelState.AddModelError(
                    "OfferingID",
                    "The student is already enrolled in this course offering."
                );
            }
        }

        if (!ModelState.IsValid)
        {
            await PopulateOfferings();
            return View();
        }

        var enrollment = new Enrollment
        {
            StudentID = studentID,
            OfferingID = offeringID
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


public async Task<IActionResult> Edit(int? id)
{
    if (id == null)
    {
        return NotFound();
    }

    var enrollment = await _context.Enrollments
        .FindAsync(id);

    if (enrollment == null)
    {
        return NotFound();
    }

    await PopulateOfferings();

    return View(enrollment);
}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        string studentID,
        int offeringID)
    {
        var enrollment = await _context.Enrollments
            .FindAsync(id);

        if (enrollment == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(studentID) || !System.Text.RegularExpressions.Regex.IsMatch(studentID, @"^\d{4}-\d{5}-[A-Z]{2}-\d$") || offeringID <= 0)
        {
            ModelState.AddModelError(
                "",
                "Please provide a valid Student ID and course offering."
            );
        }
        else
        {
            var offering = await _context.CourseOfferings
                .FirstOrDefaultAsync(o =>
                    o.OfferingID == offeringID);

            if (offering == null ||
                (offering.ProgramCode != "BSCS" &&
                offering.ProgramCode != "BSIT"))
            {
                ModelState.AddModelError(
                    "",
                    "Invalid course offering."
                );
            }
            else if (offering.AvailabilityStatus != "Available")
            {
                ModelState.AddModelError(
                    "",
                    "This course is currently unavailable."
                );
            }
            else
            {
                var isEligible = await _eligibilityService.IsEligibleAsync(
                    studentID,
                    offering.ProgramCode,
                    offering.CourseCode
                );

                if (!isEligible)
                {
                    ModelState.AddModelError(
                        "",
                        "The student is not eligible for this course."
                    );
                }

                var duplicate = await _context.Enrollments.AnyAsync(e =>
                    e.StudentID == studentID &&
                    e.OfferingID == offeringID &&
                    e.EnrollmentID != id);

                if (duplicate)
                {
                    ModelState.AddModelError(
                        "",
                        "The student is already enrolled in this offering."
                    );
                }
            }
        }

        if (!ModelState.IsValid)
        {
            await PopulateOfferings();
            return View(enrollment);
        }

        enrollment.StudentID = studentID;
        enrollment.OfferingID = offeringID;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var enrollment = await _context.Enrollments
            .FindAsync(id);

        if (enrollment == null)
        {
            return NotFound();
        }

        return View(enrollment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await _context.Enrollments
            .FindAsync(id);

        if (enrollment == null)
        {
            return NotFound();
        }

        _context.Enrollments.Remove(enrollment);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

}
