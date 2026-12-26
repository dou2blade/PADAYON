using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Services;

public sealed class AnnouncementService(PadayonContext context) : IAnnouncementService
{
    public async Task<IReadOnlyList<AnnouncementResponse>> GetAsync(
        bool archived, CancellationToken cancellationToken)
    {
        var announcements = await context.Announcements.AsNoTracking()
            .Where(announcement => announcement.Archived == archived)
            .OrderByDescending(announcement => announcement.PublishedAt)
            .ToListAsync(cancellationToken);
        return announcements.Select(ToResponse).ToList();
    }

    public async Task<AnnouncementResponse> CreateAsync(
        AnnouncementRequest request, CancellationToken cancellationToken)
    {
        var announcement = new Announcement
        {
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            PublishedAt = DateTimeOffset.UtcNow
        };
        context.Announcements.Add(announcement);
        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(announcement);
    }

    public async Task<AnnouncementResponse?> UpdateAsync(
        int id, AnnouncementRequest request, CancellationToken cancellationToken)
    {
        var announcement = await context.Announcements
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (announcement is null)
        {
            return null;
        }

        announcement.Title = request.Title.Trim();
        announcement.Body = request.Body.Trim();
        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(announcement);
    }

    public async Task<AnnouncementResponse?> SetArchivedAsync(
        int id, bool archived, CancellationToken cancellationToken)
    {
        var announcement = await context.Announcements
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (announcement is null)
        {
            return null;
        }

        announcement.Archived = archived;
        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(announcement);
    }

    private static AnnouncementResponse ToResponse(Announcement announcement) =>
        new(announcement.Id, announcement.Title, announcement.Body, announcement.PublishedAt, announcement.Archived);
}
