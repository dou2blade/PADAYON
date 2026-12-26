using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class Announcement
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Body { get; set; } = string.Empty;

    public DateTimeOffset PublishedAt { get; set; }

    public bool Archived { get; set; }
}
