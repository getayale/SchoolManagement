namespace SchoolManagement.Domain.Entities;

public class Enrollment
{
    public Guid Id { get; set; }

    public DateTime EnrollmentDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Guid StudentId { get; set; }
     public Student Student { get; set; } = null!;

     public Guid AcademicYearId { get; set; }
     public AcademicYear AcademicYear { get; set; } = null!;


     public Guid ClassSectionId { get; set; }
    public ClassSection ClassSection { get; set; } = null!;

    public ICollection<Attendance> Attendances { get; set; }
    = new List<Attendance>();
    public ICollection<ReportCard> ReportCards { get; set; }
    = new List<ReportCard>();
}