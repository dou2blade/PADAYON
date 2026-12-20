using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PADAYON.ViewModels;

public class CourseOfferingViewModel
{
    public int OfferingID { get; set; }
    
    [Required]
    public string SelectedCourse { get; set; } = string.Empty;

    [Required]
    public string AcademicYear { get; set; } = string.Empty;

    [Required]
    public string Semester { get; set; } = string.Empty;

    [Required]
    public string AvailabilityStatus { get; set; } = "Available";

    public string? UnavailabilityReason { get; set; }

    public IEnumerable<SelectListItem> Courses { get; set; }
        = new List<SelectListItem>();
}