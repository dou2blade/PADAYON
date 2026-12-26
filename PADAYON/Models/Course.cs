namespace PADAYON.Models;

public class Course
{
    public int Id { get; set; }

    public string ProgramCode { get; set; } = string.Empty;

    public int Year { get; set; }

    public string Semester { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int Units { get; set; }

    public string Prerequisite { get; set; } = "None";
}
