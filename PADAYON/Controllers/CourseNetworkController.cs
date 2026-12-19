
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
    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses
            .OrderBy(c => c.ProgramCode)
            .ThenBy(c => c.CourseCode)
            .ToListAsync();

        var prerequisites = await _context.CoursePrerequisites
            .ToListAsync();

        var viewModel = new CourseNetworkViewModel();

        viewModel.Nodes = courses.Select(c => new CourseNode
        {
            ProgramCode = c.ProgramCode,
            CourseCode = c.CourseCode,
            Title = c.Title
        }).ToList();

        viewModel.Edges = prerequisites.Select(p => new CourseEdge
        {
            Source = $"{p.PrerequisiteProgramCode}|{p.PrerequisiteCourseCode}",

            Target = $"{p.ProgramCode}|{p.CourseCode}"
        }).ToList();

        viewModel.HasCycle = HasCycle(viewModel);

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
