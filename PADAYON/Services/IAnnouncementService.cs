using PADAYON.Models;

namespace PADAYON.Services;

public interface IAnnouncementService
{
    Task<IReadOnlyList<AnnouncementResponse>> GetAsync(bool archived, CancellationToken cancellationToken);
    Task<AnnouncementResponse> CreateAsync(AnnouncementRequest request, CancellationToken cancellationToken);
    Task<AnnouncementResponse?> UpdateAsync(int id, AnnouncementRequest request, CancellationToken cancellationToken);
    Task<AnnouncementResponse?> SetArchivedAsync(int id, bool archived, CancellationToken cancellationToken);
}
