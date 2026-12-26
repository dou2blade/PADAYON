using PADAYON.Models;

namespace PADAYON.Services;

public interface ICourseService
{
    Task<IReadOnlyList<CourseResponse>> GetByProgramAsync(string programCode, CancellationToken cancellationToken);
    Task<CourseResponse?> GetAsync(string programCode, int id, CancellationToken cancellationToken);
    Task<CourseResponse> CreateAsync(string programCode, CourseRequest request, CancellationToken cancellationToken);
    Task<CourseResponse?> UpdateAsync(string programCode, int id, CourseRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string programCode, int id, CancellationToken cancellationToken);
}
