using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class Announcement
{
    public int AnnouncementId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public DateTime DateCreated { get; set; } = DateTime.Now;

    public bool IsArchived { get; set; } = false;
}