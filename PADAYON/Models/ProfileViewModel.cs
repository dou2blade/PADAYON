using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class ProfileViewModel
{
    // Filled in by the server, never trusted from the form
    public string? Email { get; set; }
    public bool IsStudent { get; set; }
    public bool HasProfile { get; set; }
    public bool StartInEditMode { get; set; }
    public DateTime? UpdatedAt { get; set; }

    [Required(ErrorMessage = "Please enter your last name.")]
    [StringLength(50)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your first name.")]
    [StringLength(50)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Middle name")]
    public string? MiddleName { get; set; }

    [StringLength(20)]
    [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "Use letters, numbers, and hyphens only.")]
    [Display(Name = "Student number")]
    public string? StudentNumber { get; set; }

    [StringLength(20)]
    [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "Use letters, numbers, and hyphens only.")]
    [Display(Name = "PUP employee number")]
    public string? EmployeeNumber { get; set; }

    public string? Campus { get; set; }
    public string? College { get; set; }
    public string? Program { get; set; }

    [Display(Name = "Year level")]
    public string? YearLevel { get; set; }

    [StringLength(30)]
    [Display(Name = "Other year level")]
    public string? OtherYearLevel { get; set; }

    // The 10 digits after +63
    [RegularExpression(@"^9\d{9}$", ErrorMessage = "Enter 10 digits starting with 9, for example 9171234567.")]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }
}