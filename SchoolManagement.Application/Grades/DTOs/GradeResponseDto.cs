namespace SchoolManagement.Application.Grades.DTOs;

public class GradeResponseDto
{
    public Guid Id { get; set; }

    public int Level { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public int SectionCount { get; set; }
}