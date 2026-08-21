namespace SchoolManagement.Api.DTOs.Teachers;

public class TeacherResponseDto
{
    public Guid Id { get; set; }

    public string TeacherCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string UniversityOrCollege { get; set; }
        = string.Empty;

    public string Department { get; set; }
        = string.Empty;

    public string Qualification { get; set; }
        = string.Empty;

    public int GraduationYear { get; set; }

    public int YearsOfExperience { get; set; }

    public DateOnly HireDate { get; set; }

    public bool IsActive { get; set; }

    public string? ProfilePhotoUrl { get; set; }

public string? EducationDocumentUrl { get; set; }

public string? ExperienceDocumentUrl { get; set; }
}