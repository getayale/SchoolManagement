namespace SchoolManagement.Domain.Entities;

public class AcademicYear
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool IsCurrent { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();

    public ICollection<SubjectAssignment> SubjectAssignments { get; set; }
        = new List<SubjectAssignment>();

    public ICollection<Semester> Semesters { get; set; }
        = new List<Semester>();
}