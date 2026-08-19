using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Application.Semesters.DTOs;

public class SemesterResponseDto
{
    public Guid Id { get; set; }

    public SemesterType Type { get; set; }

    public decimal MaximumMark { get; set; }

    public Guid AcademicYearId { get; set; }

    public string AcademicYearName { get; set; } = string.Empty;

    public bool IsCurrent { get; set; }

    public bool IsActive { get; set; }
}