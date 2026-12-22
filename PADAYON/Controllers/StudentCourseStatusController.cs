using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Controllers;

public class StudentCourseStatusController : Controller
{
    private readonly ApplicationDbContext _context;

    public StudentCourseStatusController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var statuses = await _context.StudentCourseStatuses
            .OrderBy(s => s.StudentID)
            .ThenBy(s => s.ProgramCode)
            .ThenBy(s => s.CourseCode)
            .ToListAsync();

        return View(statuses);
    }

    private async Task PopulateCourses()
    {
        var courses = await _context.Courses
            .Where(c => c.ProgramCode == "BSCS" || c.ProgramCode == "BSIT")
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
        await PopulateCourses();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string studentID, string? selectedCourse, string status)
    {
        if (string.IsNullOrWhiteSpace(studentID) || !System.Text.RegularExpressions.Regex.IsMatch(studentID, @"^\d{4}-\d{5}-[A-Z]{2}-\d$"))
        {
            ModelState.AddModelError("StudentID", "Please enter a valid Student ID in the format YYYY-XXXXX-MN-0."
            );
        }

        if (string.IsNullOrWhiteSpace(selectedCourse))
        {
            ModelState.AddModelError("SelectedCourse", "Please select a course."
            );
        }

        if (status != "Passed" && status != "Failed" && status != "Taking")
        {
            ModelState.AddModelError("Status", "Please select a valid academic status."
            );
        }

        var courseKeys = selectedCourse?.Split('|');

        if (courseKeys == null || courseKeys.Length != 2)
        {
            ModelState.AddModelError("SelectedCourse", "Invalid course selection."
            );
        }

        if (!ModelState.IsValid)
        {
            await PopulateCourses();
            return View();
        }

        var programCode = courseKeys![0];
        var courseCode = courseKeys[1];

        var courseExists = await _context.Courses.AnyAsync(c =>
            c.ProgramCode == programCode &&
            c.CourseCode == courseCode &&
            (c.ProgramCode == "BSCS" || c.ProgramCode == "BSIT"));

        if (!courseExists)
        {
            ModelState.AddModelError("SelectedCourse", "The selected course does not exist."
            );

            await PopulateCourses();
            return View();
        }

        var duplicate = await _context.StudentCourseStatuses.AnyAsync(s =>
            s.StudentID == studentID &&
            s.ProgramCode == programCode &&
            s.CourseCode == courseCode);

        if (duplicate)
        {
            ModelState.AddModelError("SelectedCourse", "A status record already exists for this student and course."
            );

            await PopulateCourses();
            return View();
        }

        var studentStatus = new StudentCourseStatus
        {
            StudentID = studentID,
            ProgramCode = programCode,
            CourseCode = courseCode,
            Status = status
        };

        _context.StudentCourseStatuses.Add(studentStatus);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

public async Task<IActionResult> Edit(string studentID, string programCode, string courseCode)
{
    var studentStatus = await _context.StudentCourseStatuses
        .FirstOrDefaultAsync(s =>
            s.StudentID == studentID &&
            s.ProgramCode == programCode &&
            s.CourseCode == courseCode);

    if (studentStatus == null)
    {
        return NotFound();
    }

    return View(studentStatus);
}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string studentID, string programCode, string courseCode, string status)
    {
        if (status != "Passed" && status != "Failed" && status != "Taking")
        {
            ModelState.AddModelError("Status", "Please select a valid academic status."
            );

            var invalidRecord = await _context.StudentCourseStatuses
                .FirstOrDefaultAsync(s =>
                    s.StudentID == studentID &&
                    s.ProgramCode == programCode &&
                    s.CourseCode == courseCode);

            if (invalidRecord == null)
            {
                return NotFound();
            }

            return View(invalidRecord);
        }

        var studentStatus = await _context.StudentCourseStatuses
            .FirstOrDefaultAsync(s =>
                s.StudentID == studentID &&
                s.ProgramCode == programCode &&
                s.CourseCode == courseCode);

        if (studentStatus == null)
        {
            return NotFound();
        }

        studentStatus.Status = status;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
