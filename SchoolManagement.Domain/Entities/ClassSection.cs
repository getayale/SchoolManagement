namespace SchoolManagement.Domain.Entities;

public class ClassSection
{
    public Guid Id { get; set; }

    public string SectionName { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public bool IsActive { get; set; } = true;


    public Guid GradeId { get; set; }
    public Grade Grade { get; set; } = null!;

    public Guid HomeroomTeacherId { get; set; }
    public Teacher HomeroomTeacher { get; set; } = null!;
    public ICollection<Enrollment> Enrollments { get; set; }
    = new List<Enrollment>();
    public ICollection<SubjectAssignment> SubjectAssignments { get; set; }
    = new List<SubjectAssignment>();
}