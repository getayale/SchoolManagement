namespace SchoolManagement.Domain.Entities;

public class ReportCard
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public Guid EnrollmentId { get; set; }

    public Enrollment Enrollment { get; set; } = null!;

    public Guid SemesterId { get; set; }

    public Semester Semester { get; set; } = null!;

    public decimal TotalMark { get; set; }

    public decimal AverageMark { get; set; }

    public string? TeacherComment { get; set; }

    public DateTime GeneratedAt { get; set; }

    public bool IsPublished { get; set; }
}