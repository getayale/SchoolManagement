namespace SchoolManagement.Domain.Entities;
public class Subject
{
    public Guid Id { get; set; }

    public string SubjectCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<SubjectAssignment> SubjectAssignments { get; set; }
    = new List<SubjectAssignment>();
}