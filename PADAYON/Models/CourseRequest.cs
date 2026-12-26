using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

/// <summary>Course fields accepted when creating or updating a curriculum course.</summary>
public sealed record CourseRequest
{
    [Range(1, 4)]
    public int Year { get; init; }

    [Required, StringLength(30)]
    public string Semester { get; init; } = string.Empty;

    [Required, RegularExpression("^(LEC|LAB)$")]
    public string Type { get; init; } = string.Empty;

    [Required, StringLength(20)]
    public string Code { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Range(0, 5)]
    public int Units { get; init; }

    [StringLength(100)]
    public string Prerequisite { get; init; } = "None";
}
