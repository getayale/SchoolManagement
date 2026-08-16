namespace SchoolManagement.Domain.Entities;

public class SchoolEvent
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Location { get; set; }

    public bool IsPublished { get; set; }
}