
using SchoolManagement.Domain.Entities.Enums;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class Student
{
    public Guid Id { get; set; }

    public string StudentCode { get; set; } = string.Empty;

    // Personal Information
    public string FullName { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }
    public string? NationalIdNumber { get; set; }

public AdmissionType AdmissionType { get; set; }

    // Family Information
    public string? FatherName { get; set; }

    public string? FatherPhone { get; set; }

    public string? FatherEmail { get; set; }

    public string? MotherName { get; set; }


    public string? MotherPhone { get; set; }

    public string? MotherEmail { get; set; }

    public string? GuardianName { get; set; }

    public string? GuardianPhone { get; set; }

    public string? GuardianEmail { get; set; }
     public StudentStatus Status { get; set; } = StudentStatus.Active;

    // Academic Information
    public DateOnly AdmissionDate { get; set; }

    public bool IsActive { get; set; } = true;


    public uint Version { get; set; }


    public ICollection<Enrollment> Enrollments{get;set;}=new List<Enrollment>();
    public ICollection<Attendance> Attendances { get; set; }
    = new List<Attendance>();
    public ICollection<StudentResult> StudentResults { get; set; }
    = new List<StudentResult>();

    public ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; }
    = new List<AssignmentSubmission>();

    public ICollection<ReportCard> ReportCards { get; set; }
    = new List<ReportCard>();
    public ICollection<SchoolFee> SchoolFees { get; set; }
    = new List<SchoolFee>();
public ICollection<StudentDocument> Documents { get; set; }
    = new List<StudentDocument>();

}