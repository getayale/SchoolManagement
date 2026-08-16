using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class Assignment
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public AssignmentType Type { get; set; }

    public DateTime AssignedDate { get; set; }

    public DateTime DueDate { get; set; }

    public Guid SubjectAssignmentId { get; set; }

    public SubjectAssignment SubjectAssignment { get; set; } = null!;

    public ICollection<AssignmentSubmission> Submissions { get; set; }
        = new List<AssignmentSubmission>();

    public bool IsPublished { get; set; }
}