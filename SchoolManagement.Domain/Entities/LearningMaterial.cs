namespace SchoolManagement.Domain.Entities;

public class LearningMaterial
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileUrl { get; set; } = string.Empty;

    public string? FileName { get; set; }

    public string? ContentType { get; set; }

    public DateTime UploadedAt { get; set; }

    public Guid SubjectAssignmentId { get; set; }

    public SubjectAssignment SubjectAssignment { get; set; } = null!;

    public bool IsPublished { get; set; }
}