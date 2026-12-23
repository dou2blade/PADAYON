namespace PADAYON.ViewModels;

public class AvailableCourseViewModel
{
    public int OfferingID { get; set; }

    public string ProgramCode { get; set; } = string.Empty;

    public string CourseCode { get; set; } = string.Empty;

    public string CourseTitle { get; set; } = string.Empty;

    public string AcademicYear { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;
}