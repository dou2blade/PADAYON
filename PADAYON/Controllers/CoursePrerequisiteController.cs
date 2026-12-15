
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;
using PADAYON.ViewModels;

namespace PADAYON.Controllers;

public class CoursePrerequisiteController : Controller
{
    private readonly ApplicationDbContext _context;

    public CoursePrerequisiteController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses
            .OrderBy(c => c.ProgramCode)
            .ThenBy(c => c.CourseCode)
            .ToListAsync();

        var prerequisites = await _context.CoursePrerequisites
            .OrderBy(p => p.ProgramCode)
            .ThenBy(p => p.CourseCode)
            .ToListAsync();

        var viewModel = new CoursePrerequisiteViewModel
        {
            Courses = courses.Select(c => new SelectListItem
            {
                Value = $"{c.ProgramCode}|{c.CourseCode}",
                Text = $"{c.ProgramCode} - {c.CourseCode} - {c.Title}"
            }).ToList(),

            ExistingPrerequisites = prerequisites,

            CourseTitles = courses.ToDictionary(
            c => $"{c.ProgramCode}|{c.CourseCode}",
            c => c.Title
            )
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CoursePrerequisiteViewModel viewModel)
    {
        if (string.IsNullOrWhiteSpace(viewModel.SelectedCourse) ||
            string.IsNullOrWhiteSpace(viewModel.SelectedPrerequisite))
        {
            TempData["Error"] = "Please select both courses.";
            return RedirectToAction(nameof(Index));
        }
        var dependentParts = viewModel.SelectedCourse.Split('|');
        var prerequisiteParts = viewModel.SelectedPrerequisite.Split('|');

        if (dependentParts.Length != 2 || prerequisiteParts.Length != 2)
        {
            TempData["Error"] = "Invalid course selection.";
            return RedirectToAction(nameof(Index));
        }

        var programCode = dependentParts[0];
        var courseCode = dependentParts[1];

        var prerequisiteProgramCode = prerequisiteParts[0];
        var prerequisiteCourseCode = prerequisiteParts[1];

        if (programCode == prerequisiteProgramCode &&
            courseCode == prerequisiteCourseCode)
        {
            TempData["Error"] = "A course cannot be its own prerequisite.";
            return RedirectToAction(nameof(Index));
        }

        var dependentExists = await _context.Courses.AnyAsync(c =>
            c.ProgramCode == programCode &&
            c.CourseCode == courseCode);

        var prerequisiteExists = await _context.Courses.AnyAsync(c =>
            c.ProgramCode == prerequisiteProgramCode &&
            c.CourseCode == prerequisiteCourseCode);

        if (!dependentExists || !prerequisiteExists)
        {
            TempData["Error"] = "One or both selected courses do not exist.";
            return RedirectToAction(nameof(Index));
        }

        var alreadyExists = await _context.CoursePrerequisites.AnyAsync(p =>
            p.ProgramCode == programCode &&
            p.CourseCode == courseCode &&
            p.PrerequisiteProgramCode == prerequisiteProgramCode &&
            p.PrerequisiteCourseCode == prerequisiteCourseCode);

        if (alreadyExists)
        {
            TempData["Error"] = "This prerequisite relationship already exists.";
            return RedirectToAction(nameof(Index));
        }

       var createsCycle = await WouldCreateCycle(
        programCode,
        courseCode,
        prerequisiteProgramCode,
        prerequisiteCourseCode);

        if (createsCycle)
        {
            TempData["Error"] =
                "This prerequisite would create a cycle in the course network.";

            return RedirectToAction(nameof(Index));
        }
        var prerequisite = new CoursePrerequisite
        {
            ProgramCode = programCode,
            CourseCode = courseCode,
            PrerequisiteProgramCode = prerequisiteProgramCode,
            PrerequisiteCourseCode = prerequisiteCourseCode
        };

        _context.CoursePrerequisites.Add(prerequisite);

        await _context.SaveChangesAsync();

        TempData["Success"] = "Prerequisite assigned successfully.";

        return RedirectToAction(nameof(Index));
    }


    private async Task<bool> WouldCreateCycle(
        string dependentProgramCode,
        string dependentCourseCode,
        string prerequisiteProgramCode,
        string prerequisiteCourseCode)
    {
        var relationships = await _context.CoursePrerequisites
            .ToListAsync();

        var visited = new HashSet<string>();
        var stack = new Stack<string>();

        string start = $"{dependentProgramCode}|{dependentCourseCode}";
        string target = $"{prerequisiteProgramCode}|{prerequisiteCourseCode}";

        stack.Push(start);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (current == target)
            {
                return true;
            }

            if (!visited.Add(current))
            {
                continue;
            }

            var dependents = relationships
                .Where(p =>
                    $"{p.PrerequisiteProgramCode}|{p.PrerequisiteCourseCode}" == current)
                .Select(p => $"{p.ProgramCode}|{p.CourseCode}");

            foreach (var dependent in dependents)
            {
                if (!visited.Contains(dependent))
                {
                    stack.Push(dependent);
                }
            }
        }

        return false;
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        string programCode,
        string courseCode,
        string prerequisiteProgramCode,
        string prerequisiteCourseCode)
    {
        var prerequisite = await _context.CoursePrerequisites
            .FirstOrDefaultAsync(p =>
                p.ProgramCode == programCode &&
                p.CourseCode == courseCode &&
                p.PrerequisiteProgramCode == prerequisiteProgramCode &&
                p.PrerequisiteCourseCode == prerequisiteCourseCode);

        if (prerequisite == null)
        {
            TempData["Error"] = "Prerequisite relationship not found.";
            return RedirectToAction(nameof(Index));
        }

        _context.CoursePrerequisites.Remove(prerequisite);

        await _context.SaveChangesAsync();

        TempData["Success"] = "Prerequisite removed successfully.";

        return RedirectToAction(nameof(Index));
    }


}
