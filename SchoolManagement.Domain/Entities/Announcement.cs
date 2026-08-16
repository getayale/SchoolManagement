namespace SchoolManagement.Domain.Entities;

public class Announcement
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime PublishedAt { get; set; }

    public DateTime? ExpireAt { get; set; }

    public bool IsPublished { get; set; }
}