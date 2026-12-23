namespace PADAYON.ViewModels;

public class CourseNetworkViewModel
{
    public List<CourseNode> Nodes { get; set; } = new();

    public List<CourseEdge> Edges { get; set; } = new();

    public bool HasCycle { get; set; }

    public string AcademicYear { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public string ProgramCode { get; set; } = "BSCS";

    public string UserId { get; set; } = string.Empty;
}

public class CourseNode
{
    public string ProgramCode { get; set; } = "BSCS";

    public string CourseCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public int Units { get; set; }

    public int Term { get; set; }

    public string AvailabilityStatus { get; set; } = "Not Recorded";

    public string StudentStatus { get; set; } = "Not Recorded";

    public string EligibilityStatus { get; set; } = "Not Calculated";

    public string? UnavailabilityReason { get; set; }
}

public class CourseEdge
{
    public string Source { get; set; } = string.Empty;

    public string Target { get; set; } = string.Empty;
}
