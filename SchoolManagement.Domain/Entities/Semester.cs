using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class Semester
{
    public Guid Id { get; set; }

    public SemesterType Type { get; set; }

    public decimal MaximumMark { get; set; }

    public bool IsCurrent { get; set; }

    public bool IsActive { get; set; } = true;

    public Guid AcademicYearId { get; set; }

    public AcademicYear AcademicYear { get; set; } = null!;

    public ICollection<Assessment> Assessments { get; set; }
        = new List<Assessment>();

    public ICollection<ReportCard> ReportCards { get; set; }
        = new List<ReportCard>();

    public ICollection<SchoolFee> SchoolFees { get; set; }
        = new List<SchoolFee>();
}