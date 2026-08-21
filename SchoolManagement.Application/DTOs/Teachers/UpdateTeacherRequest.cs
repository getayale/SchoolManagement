using Microsoft.AspNetCore.Http;
namespace SchoolManagement.Api.DTOs.Teachers;

public class UpdateTeacherRequest
{
    
    public string FullName { get; set; }
        = string.Empty;

    public string Gender { get; set; }
        = string.Empty;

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

    public IFormFile? ProfilePhoto { get; set; }

public IFormFile? EducationDocument { get; set; }

public IFormFile? ExperienceDocument { get; set; }
}