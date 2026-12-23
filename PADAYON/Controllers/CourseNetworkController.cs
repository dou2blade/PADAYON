using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.ViewModels;
using PADAYON.Services;

namespace PADAYON.Controllers;

public class CourseNetworkController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CourseEligibilityService _eligibilityService;

    public CourseNetworkController(ApplicationDbContext context, CourseEligibilityService eligibilityService)
    {
        _context = context;
        _eligibilityService = eligibilityService;
    }

    public async Task<IActionResult> Index(string? academicYear, string? semester, string? programCode, string? userId)
    {
        academicYear ??= "2026-2027";
        semester ??= "First Semester";

        var allowedPrograms = new[] { "BSCS", "BSIT" };

        if (string.IsNullOrEmpty(programCode) ||
            !allowedPrograms.Contains(programCode))
        {
            programCode = "BSCS";
        }

        var courses = await _context.Courses
            .Where(c => c.ProgramCode == programCode)
            .OrderBy(c => c.CourseCode)
            .ToListAsync();

        var prerequisites = await _context.CoursePrerequisites
            .Where(p => p.ProgramCode == programCode)
            .ToListAsync();

        var externalPrerequisiteCourses = await (
            from course in _context.Courses
            join prerequisite in _context.CoursePrerequisites
                on new { course.ProgramCode, course.CourseCode }
                equals new
                {
                    ProgramCode = prerequisite.PrerequisiteProgramCode,
                    CourseCode = prerequisite.PrerequisiteCourseCode
                }
            where prerequisite.ProgramCode == programCode
                && course.ProgramCode != programCode
            select course
        ).Distinct().ToListAsync();

        courses.AddRange(externalPrerequisiteCourses);

        var relevantProgramCodes = courses
            .Select(c => c.ProgramCode)
            .Distinct()
            .ToList();

        var offerings = await _context.CourseOfferings
            .Where(o => relevantProgramCodes.Contains(o.ProgramCode) &&
                        o.AcademicYear == academicYear &&
                        o.Semester == semester)
            .ToListAsync();

        var studentStatuses = string.IsNullOrWhiteSpace(userId)
            ? new List<Models.StudentCourseStatus>()
            : await _context.StudentCourseStatuses
                .Where(s => s.UserId == userId)
                .ToListAsync();

        var viewModel = new CourseNetworkViewModel
        {
            AcademicYear = academicYear,
            Semester = semester,
            ProgramCode = programCode,
            UserId = userId ?? string.Empty
        };

        viewModel.Nodes = new List<CourseNode>();

        foreach (var course in courses)
        {
            var offering = offerings.FirstOrDefault(o => o.ProgramCode == course.ProgramCode && o.CourseCode == course.CourseCode);

            var studentStatus = studentStatuses.FirstOrDefault(s => s.ProgramCode == course.ProgramCode && s.CourseCode == course.CourseCode);

            var eligibilityStatus = "Not Calculated";

            if (!string.IsNullOrWhiteSpace(userId) && studentStatus == null)
            {
                var isEligible = await _eligibilityService.IsEligibleAsync(userId, course.ProgramCode, course.CourseCode
                );

                eligibilityStatus = isEligible ? "Eligible" : "Blocked";
            }

            viewModel.Nodes.Add(new CourseNode
            {
                ProgramCode = course.ProgramCode,
                CourseCode = course.CourseCode,
                Title = course.Title,
                Units = course.Units,
                Term = course.Term,

                AvailabilityStatus = offering?.AvailabilityStatus
                    ?? "Not Recorded",

                UnavailabilityReason = offering?.UnavailabilityReason,

                StudentStatus = studentStatus?.Status ?? "Not Recorded",

                EligibilityStatus = eligibilityStatus
            });
        }

        viewModel.Edges = prerequisites.Select(p => new CourseEdge
        {
            Source = $"{p.PrerequisiteProgramCode}|{p.PrerequisiteCourseCode}",
            Target = $"{p.ProgramCode}|{p.CourseCode}"
        }).ToList();

        viewModel.HasCycle = HasCycle(viewModel);
    
        ViewBag.AcademicYears = await _context.CourseOfferings
            .Where(o => o.ProgramCode == programCode)
            .Select(o => o.AcademicYear)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();

        if (!((List<string>)ViewBag.AcademicYears).Contains(academicYear))
        {
            ((List<string>)ViewBag.AcademicYears).Add(academicYear);
        }

        return View(viewModel);
    }

    private bool HasCycle(CourseNetworkViewModel network)
    {
        var adjacencyList = network.Nodes.ToDictionary(
            node => $"{node.ProgramCode}|{node.CourseCode}",
            node => new List<string>()
        );

        foreach (var edge in network.Edges)
        {
            adjacencyList[edge.Source].Add(edge.Target);
        }

        var visiting = new HashSet<string>();

        var visited = new HashSet<string>();

        foreach (var node in adjacencyList.Keys)
        {
            if (DFS(node))
            {
                return true;
            }
        }

        return false;

        bool DFS(string current)
        {
            if (visiting.Contains(current))
            {
                return true;
            }

            if (visited.Contains(current))
            {
                return false;
            }

            visiting.Add(current);

            foreach (var neighbor in adjacencyList[current])
            {
                if (DFS(neighbor))
                {
                    return true;
                }
            }

            visiting.Remove(current);
            visited.Add(current);

            return false;
        }
    }

}
