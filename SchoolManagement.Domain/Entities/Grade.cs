namespace SchoolManagement.Domain.Entities;

public class Grade
{
    public Guid Id { get; set; }

    public int Level { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<ClassSection> ClassSections { get; set; }
        = new List<ClassSection>();
}