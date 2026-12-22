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

    public async Task<IActionResult> Index(string? academicYear, string? semester, string? programCode)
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
            .Where(p => p.ProgramCode == programCode &&
                        p.PrerequisiteProgramCode == programCode)
            .ToListAsync();

        var offerings = await _context.CourseOfferings
            .Where(o => o.ProgramCode == programCode &&
                        o.AcademicYear == academicYear &&
                        o.Semester == semester)
            .ToListAsync();

        var viewModel = new CourseNetworkViewModel
        {
            AcademicYear = academicYear,
            Semester = semester,
            ProgramCode = programCode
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
