using Microsoft.EntityFrameworkCore;
using PADAYON.Data;

namespace PADAYON.Services;

public class CourseEligibilityService
{
    private readonly ApplicationDbContext _context;

    public CourseEligibilityService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsEligibleAsync(
        string studentID,
        string programCode,
        string courseCode)
    {
        var currentStatus = await _context.StudentCourseStatuses
            .FirstOrDefaultAsync(s =>
                s.StudentID == studentID &&
                s.ProgramCode == programCode &&
                s.CourseCode == courseCode);
        if (currentStatus != null &&
            (currentStatus.Status == "Passed" ||
             currentStatus.Status == "Taking"))
        {
            return false;
        }

        var prerequisites = await _context.CoursePrerequisites
            .Where(p =>
                p.ProgramCode == programCode &&
                p.CourseCode == courseCode)
            .ToListAsync();

        foreach (var prerequisite in prerequisites)
        {
            var prerequisitePassed =
                await _context.StudentCourseStatuses.AnyAsync(s =>
                    s.StudentID == studentID &&
                    s.ProgramCode == prerequisite.PrerequisiteProgramCode &&
                    s.CourseCode == prerequisite.PrerequisiteCourseCode &&
                    s.Status == "Passed");

            if (!prerequisitePassed)
            {
                return false;
            }
        }

        return true;
    }
}
