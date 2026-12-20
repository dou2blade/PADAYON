
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.ViewModels;

namespace PADAYON.Controllers;

public class CourseNetworkController : Controller
{
    private readonly ApplicationDbContext _context;

    public CourseNetworkController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? academicYear, string? semester)
    {
        academicYear ??= "2026-2027";
        semester ??= "First Semester";

        var courses = await _context.Courses
            .OrderBy(c => c.ProgramCode)
            .ThenBy(c => c.CourseCode)
            .ToListAsync();

        var prerequisites = await _context.CoursePrerequisites
            .ToListAsync();

        var offerings = await _context.CourseOfferings
            .Where(o => o.AcademicYear == academicYear &&
                        o.Semester == semester)
            .ToListAsync();

        var viewModel = new CourseNetworkViewModel
        {
            AcademicYear = academicYear,
            Semester = semester
        };

        viewModel.Nodes = courses.Select(c =>
        {
            var offering = offerings.FirstOrDefault(o =>
                o.ProgramCode == c.ProgramCode &&
                o.CourseCode == c.CourseCode);

            return new CourseNode
            {
                ProgramCode = c.ProgramCode,
                CourseCode = c.CourseCode,
                Title = c.Title,
                Units = c.Units,
                Term = c.Term,

                AvailabilityStatus = offering?.AvailabilityStatus
                    ?? "Not Recorded",

                UnavailabilityReason = offering?.UnavailabilityReason
            };
        }).ToList();

        viewModel.Edges = prerequisites.Select(p => new CourseEdge
        {
            Source = $"{p.PrerequisiteProgramCode}|{p.PrerequisiteCourseCode}",
            Target = $"{p.ProgramCode}|{p.CourseCode}"
        }).ToList();

        viewModel.HasCycle = HasCycle(viewModel);
    
        ViewBag.AcademicYears = await _context.CourseOfferings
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


    [HttpGet]
    public async Task<IActionResult> SimulateFailure(string failedCourse)
    {
        if (string.IsNullOrEmpty(failedCourse))
        {
            return BadRequest(new { message = "Please select a course." });
        }

        var courses = await _context.Courses.ToListAsync();

        var prerequisites = await _context.CoursePrerequisites.ToListAsync();

        var adjacencyList = courses.ToDictionary(
            c => $"{c.ProgramCode}|{c.CourseCode}",
            c => new List<string>()
        );

        foreach (var prerequisite in prerequisites)
        {
            string source = $"{prerequisite.PrerequisiteProgramCode}|{prerequisite.PrerequisiteCourseCode}";
            string target = $"{prerequisite.ProgramCode}|{prerequisite.CourseCode}";

            adjacencyList[source].Add(target);
        }

        if (!adjacencyList.ContainsKey(failedCourse))
        {
            return NotFound(new { message = "Course not found." });
        }

        var affectedCourses = new HashSet<string>();

        var visited = new HashSet<string>();

        DFS(failedCourse);

        var affectedDetails = courses
            .Where(c => affectedCourses.Contains(
                $"{c.ProgramCode}|{c.CourseCode}"
            ))
            .Select(c => new
            {
                c.ProgramCode,
                c.CourseCode,
                c.Title,
                c.Units,
                c.Term
            })
            .ToList();

        return Json(new
        {
            affectedCourses = affectedDetails
        });

        void DFS(string current)
        {
            visited.Add(current);

            foreach (var neighbor in adjacencyList[current])
            {
                if (!visited.Contains(neighbor))
                {
                    affectedCourses.Add(neighbor);
                    DFS(neighbor);
                }
            }
        }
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
