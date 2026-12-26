namespace PADAYON.Models;

/// <summary>A curriculum course returned by the API.</summary>
public sealed record CourseResponse(
    int Id,
    string ProgramCode,
    int Year,
    string Semester,
    string Type,
    string Code,
    string Name,
    int Units,
    string Prerequisite);
