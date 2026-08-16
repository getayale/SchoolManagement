using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class Assessment
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public AssessmentType Type { get; set; }

    public decimal MaximumMark { get; set; }

    public DateTime AssessmentDate { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public Guid SemesterId { get; set; }

public Semester Semester { get; set; } = null!;

 public Guid SubjectAssignmentId { get; set; }

    public SubjectAssignment SubjectAssignment { get; set; } = null!;

   public ICollection<StudentResult> StudentResults { get; set; }
        = new List<StudentResult>();
}