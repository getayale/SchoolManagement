namespace SchoolManagement.Domain.Entities;

public class SubjectAssignment
{
    public Guid Id { get; set; }

    public Guid TeacherId { get; set; }

    public Teacher Teacher { get; set; } = null!;

    public Guid SubjectId { get; set; }

    public Subject Subject { get; set; } = null!;

    public Guid ClassSectionId { get; set; }

    public ClassSection ClassSection { get; set; } = null!;

    public Guid AcademicYearId { get; set; }

    public AcademicYear AcademicYear { get; set; } = null!;

    public bool IsActive { get; set; } = true;
    public ICollection<Assessment> Assessments { get; set; }
    = new List<Assessment>();

    public ICollection<Assignment> Assignments { get; set; }
    = new List<Assignment>();
    public ICollection<LearningMaterial> LearningMaterials { get; set; }
    = new List<LearningMaterial>();
}