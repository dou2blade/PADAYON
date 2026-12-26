using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Services;

public sealed class CourseService(PadayonContext context) : ICourseService
{
    public async Task<IReadOnlyList<CourseResponse>> GetByProgramAsync(string programCode, CancellationToken cancellationToken)
    {
        var courses = await context.Courses
            .AsNoTracking()
            .Where(course => course.ProgramCode == NormalizeProgramCode(programCode))
            .OrderBy(course => course.Year)
            .ThenBy(course => course.Semester)
            .ThenBy(course => course.Code)
            .ToListAsync(cancellationToken);
        return courses.Select(ToResponse).ToList();
    }

    public async Task<CourseResponse?> GetAsync(string programCode, int id, CancellationToken cancellationToken)
    {
        var course = await context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(course =>
                course.ProgramCode == NormalizeProgramCode(programCode) && course.Id == id, cancellationToken);
        return course is null ? null : ToResponse(course);
    }

    public async Task<CourseResponse> CreateAsync(string programCode, CourseRequest request, CancellationToken cancellationToken)
    {
        var course = new Course
        {
            ProgramCode = NormalizeProgramCode(programCode),
            Year = request.Year,
            Semester = request.Semester.Trim(),
            Type = request.Type.Trim().ToUpperInvariant(),
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Units = request.Units,
            Prerequisite = NormalizePrerequisite(request.Prerequisite)
        };

        context.Courses.Add(course);
        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(course);
    }

    public async Task<CourseResponse?> UpdateAsync(string programCode, int id, CourseRequest request, CancellationToken cancellationToken)
    {
        var course = await context.Courses.FirstOrDefaultAsync(existing =>
            existing.ProgramCode == NormalizeProgramCode(programCode) && existing.Id == id, cancellationToken);
        if (course is null)
        {
            return null;
        }

        course.Year = request.Year;
        course.Semester = request.Semester.Trim();
        course.Type = request.Type.Trim().ToUpperInvariant();
        course.Code = request.Code.Trim().ToUpperInvariant();
        course.Name = request.Name.Trim();
        course.Units = request.Units;
        course.Prerequisite = NormalizePrerequisite(request.Prerequisite);

        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(course);
    }

    public async Task<bool> DeleteAsync(string programCode, int id, CancellationToken cancellationToken)
    {
        var course = await context.Courses.FirstOrDefaultAsync(existing =>
            existing.ProgramCode == NormalizeProgramCode(programCode) && existing.Id == id, cancellationToken);
        if (course is null)
        {
            return false;
        }

        context.Courses.Remove(course);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static CourseResponse ToResponse(Course course) =>
        new(course.Id, course.ProgramCode, course.Year, course.Semester, course.Type,
            course.Code, course.Name, course.Units, course.Prerequisite);

    private static string NormalizeProgramCode(string programCode) => programCode.Trim().ToUpperInvariant();

    private static string NormalizePrerequisite(string? prerequisite) =>
        string.IsNullOrWhiteSpace(prerequisite) ? "None" : prerequisite.Trim();
}
