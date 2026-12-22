using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;
using PADAYON.ViewModels;

namespace PADAYON.Controllers;

public class CourseOfferingController : Controller
{
    private readonly ApplicationDbContext _context;

    public CourseOfferingController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var offerings = await _context.CourseOfferings
            .OrderBy(o => o.AcademicYear)
            .ThenBy(o => o.Semester)
            .ThenBy(o => o.ProgramCode)
            .ThenBy(o => o.CourseCode)
            .ToListAsync();

        return View(offerings);
    }
    private async Task PopulateCourses()
    {
        var allowedPrograms = new[] { "BSCS", "BSIT" };

        var courses = await _context.Courses
            .Where(c => allowedPrograms.Contains(c.ProgramCode))
            .OrderBy(c => c.ProgramCode)
            .ThenBy(c => c.CourseCode)
            .ToListAsync();

        ViewBag.Courses = courses.Select(c => new SelectListItem
        {
            Value = $"{c.ProgramCode}|{c.CourseCode}",
            Text = $"{c.ProgramCode} - {c.CourseCode} - {c.Title}"
        }).ToList();
    }
    public async Task<IActionResult> Create()
    {
        var viewModel = new CourseOfferingViewModel();

        await PopulateCourses();

        viewModel.Courses = ViewBag.Courses;

        return View(viewModel);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseOfferingViewModel viewModel)
    {
        if (string.IsNullOrWhiteSpace(viewModel.SelectedCourse))
        {
            ModelState.AddModelError("SelectedCourse", "Please select a course.");
        }

        if (viewModel.Semester != "First Semester" && viewModel.Semester != "Second Semester" && viewModel.Semester != "Summer")
        {
            ModelState.AddModelError("Semester", "Please select a valid semester.");
        }
        var academicYear = viewModel.AcademicYear ?? "";

        var parts = academicYear.Split('-');

        if (parts.Length != 2 ||
            parts[0].Length != 4 ||
            parts[1].Length != 4 ||
            !int.TryParse(parts[0], out var startYear) ||
            !int.TryParse(parts[1], out var endYear) ||
            endYear != startYear + 1)
        {
            ModelState.AddModelError(
                "AcademicYear",
                "Academic Year must follow the format YYYY-YYYY (e.g., 2026-2027)."
            );
        }

        if (viewModel.AvailabilityStatus != "Available" && viewModel.AvailabilityStatus != "Unavailable")
        {
            ModelState.AddModelError("AvailabilityStatus", "Please select a valid availability status.");
        }

        if (viewModel.AvailabilityStatus == "Unavailable" && string.IsNullOrWhiteSpace(viewModel.UnavailabilityReason))
        {
            ModelState.AddModelError("UnavailabilityReason", "Please provide a reason.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;
            return View(viewModel);
        }

        var courseKeys = viewModel.SelectedCourse!.Split('|');

        if (courseKeys.Length != 2)
        {
            ModelState.AddModelError("SelectedCourse", "Invalid course selection.");
            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;
            return View(viewModel);
        }

        var programCode = courseKeys[0];
        var courseCode = courseKeys[1];

        var courseExists = await _context.Courses.AnyAsync(c => c.ProgramCode == programCode && c.CourseCode == courseCode);

        if (!courseExists)
        {
            ModelState.AddModelError("SelectedCourse", "The selected course does not exist.");
            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;
            return View(viewModel);
        }

        var offeringExists = await _context.CourseOfferings.AnyAsync(o =>
            o.ProgramCode == programCode &&
            o.CourseCode == courseCode &&
            o.AcademicYear == academicYear &&
            o.Semester == viewModel.Semester);

        if (offeringExists)
        {
            ModelState.AddModelError("SelectedCourse",
                "An offering for this course already exists for the selected academic year and semester.");

            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;

            return View(viewModel);
        }

        var offering = new CourseOffering
        {
            ProgramCode = programCode,
            CourseCode = courseCode,
            AcademicYear = academicYear,
            Semester = viewModel.Semester,
            AvailabilityStatus = viewModel.AvailabilityStatus,
            UnavailabilityReason = viewModel.AvailabilityStatus == "Unavailable"
                ? viewModel.UnavailabilityReason?.Trim() ?? string.Empty
                : null
        };

        _context.CourseOfferings.Add(offering);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var offering = await _context.CourseOfferings
            .FirstOrDefaultAsync(o => o.OfferingID == id);

        if (offering == null)
        {
            return NotFound();
        }

        var viewModel = new CourseOfferingViewModel
        {
            OfferingID = offering.OfferingID,
            SelectedCourse = $"{offering.ProgramCode}|{offering.CourseCode}",
            AcademicYear = offering.AcademicYear,
            Semester = offering.Semester,
            AvailabilityStatus = offering.AvailabilityStatus,
            UnavailabilityReason = offering.UnavailabilityReason
        };

        await PopulateCourses();
        viewModel.Courses = ViewBag.Courses;

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseOfferingViewModel viewModel)
    {
        if (id != viewModel.OfferingID)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(viewModel.SelectedCourse))
        {
            ModelState.AddModelError("SelectedCourse", "Please select a course.");
        }

        if (viewModel.Semester != "First Semester" &&
            viewModel.Semester != "Second Semester" &&
            viewModel.Semester != "Summer")
        {
            ModelState.AddModelError("Semester", "Please select a valid semester.");
        }

        var academicYear = viewModel.AcademicYear ?? "";

        var parts = academicYear.Split('-');

        if (parts.Length != 2 ||
            parts[0].Length != 4 ||
            parts[1].Length != 4 ||
            !int.TryParse(parts[0], out var startYear) ||
            !int.TryParse(parts[1], out var endYear) ||
            endYear != startYear + 1)
        {
            ModelState.AddModelError(
                "AcademicYear",
                "Academic Year must follow the format YYYY-YYYY (e.g., 2026-2027)."
            );
        }

        if (viewModel.AvailabilityStatus != "Available" &&
            viewModel.AvailabilityStatus != "Unavailable")
        {
            ModelState.AddModelError("AvailabilityStatus", "Please select a valid availability status.");
        }

        if (viewModel.AvailabilityStatus == "Unavailable" &&
            string.IsNullOrWhiteSpace(viewModel.UnavailabilityReason))
        {
            ModelState.AddModelError("UnavailabilityReason", "Please provide a reason.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;
            return View(viewModel);
        }

        var courseKeys = viewModel.SelectedCourse!.Split('|');

        if (courseKeys.Length != 2)
        {
            ModelState.AddModelError("SelectedCourse", "Invalid course selection.");
            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;
            return View(viewModel);
        }

        var programCode = courseKeys[0];
        var courseCode = courseKeys[1];

        var courseExists = await _context.Courses.AnyAsync(c =>
            c.ProgramCode == programCode &&
            c.CourseCode == courseCode);

        if (!courseExists)
        {
            ModelState.AddModelError("SelectedCourse", "The selected course does not exist.");
            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;
            return View(viewModel);
        }

        var duplicateExists = await _context.CourseOfferings.AnyAsync(o =>
            o.ProgramCode == programCode &&
            o.CourseCode == courseCode &&
            o.AcademicYear == academicYear &&
            o.Semester == viewModel.Semester &&
            o.OfferingID != id);

        if (duplicateExists)
        {
            ModelState.AddModelError("SelectedCourse",
                "An offering for this course already exists for the selected academic year and semester.");
            await PopulateCourses();
            viewModel.Courses = ViewBag.Courses;
            return View(viewModel);
        }

        var offering = await _context.CourseOfferings
            .FirstOrDefaultAsync(o => o.OfferingID == id);

        if (offering == null)
        {
            return NotFound();
        }

        offering.ProgramCode = programCode;
        offering.CourseCode = courseCode;
        offering.AcademicYear = academicYear;
        offering.Semester = viewModel.Semester;
        offering.AvailabilityStatus = viewModel.AvailabilityStatus;
        offering.UnavailabilityReason = viewModel.AvailabilityStatus == "Unavailable"
            ? viewModel.UnavailabilityReason?.Trim() ?? string.Empty
            : null;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var offering = await _context.CourseOfferings
            .FirstOrDefaultAsync(o => o.OfferingID == id);

        if (offering == null)
        {
            return NotFound();
        }

        _context.CourseOfferings.Remove(offering);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}