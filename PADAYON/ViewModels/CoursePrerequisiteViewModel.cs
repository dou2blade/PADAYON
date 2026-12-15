using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using PADAYON.Models;

namespace PADAYON.ViewModels;

public class CoursePrerequisiteViewModel
{
    [Required]
    public string SelectedCourse { get; set; } = string.Empty;

    [Required]
    public string SelectedPrerequisite { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> Courses { get; set; }
        = new List<SelectListItem>();

    public List<CoursePrerequisite> ExistingPrerequisites { get; set; }
        = new List<CoursePrerequisite>();
    
    public Dictionary<string, string> CourseTitles { get; set; }
        = new Dictionary<string, string>();
}

