namespace SchoolManagement.Domain.Entities;

public class StudentResult
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public Guid AssessmentId { get; set; }

    public Assessment Assessment { get; set; } = null!;

    public decimal Mark { get; set; }

    public string? TeacherComment { get; set; }

    public DateTime RecordedAt { get; set; }

    public bool IsPublished { get; set; }
}