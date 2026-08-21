namespace SchoolManagement.Domain.Entities;

public class Teacher
{
    public Guid Id { get; set; }

    // Identification
    public string TeacherCode { get; set; } = string.Empty;

    // Personal Information
    public string FullName { get; set; } = string.Empty;


    public string Gender { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    // Education
    public string UniversityOrCollege { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public string Qualification { get; set; } = string.Empty;

    public int GraduationYear { get; set; }

    // Professional Information
    public int YearsOfExperience { get; set; }

    // Employment
    public DateOnly HireDate { get; set; }

    public bool IsActive { get; set; } = true;

    public string? ProfilePhotoUrl { get; set; }

public string? EducationDocumentUrl { get; set; }

public string? ExperienceDocumentUrl { get; set; }


    public ICollection<ClassSection> HomeroomSections { get; set; }
    = new List<ClassSection>();

    public ICollection<SubjectAssignment> SubjectAssignments { get; set; }
    = new List<SubjectAssignment>();
}