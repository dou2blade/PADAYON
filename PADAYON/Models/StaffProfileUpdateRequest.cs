using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public sealed record StaffProfileUpdateRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [StringLength(100)]
    public string MiddleName { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Campus { get; init; } = string.Empty;

    [StringLength(150)]
    public string Department { get; init; } = string.Empty;
}
