namespace SchoolManagement.Domain.Entities;

public class AssignmentSubmission
{
    public Guid Id { get; set; }

    public Guid AssignmentId { get; set; }

    public Assignment Assignment { get; set; } = null!;

    public Guid StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public DateTime SubmittedAt { get; set; }

    public string? FileUrl { get; set; }

    public string? Comment { get; set; }

    public decimal? Mark { get; set; }

    public string? TeacherFeedback { get; set; }

    public bool IsLate { get; set; }
}