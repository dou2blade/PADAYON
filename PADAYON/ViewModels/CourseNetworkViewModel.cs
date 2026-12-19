
namespace PADAYON.ViewModels;

public class CourseNetworkViewModel
{
    public List<CourseNode> Nodes { get; set; } = new();

    public List<CourseEdge> Edges { get; set; } = new();

    public bool HasCycle { get; set; }
}

public class CourseNode
{
    public string ProgramCode { get; set; } = string.Empty;

    public string CourseCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public int Units { get; set; }

    public string Classification { get; set; } = string.Empty;
    
    public int Term { get; set; }
}

public class CourseEdge
{
    public string Source { get; set; } = string.Empty;

    public string Target { get; set; } = string.Empty;
}
