
using SchoolManagement.Application.Common.Models;
using SchoolManagement.Domain.Entities.Enums;
namespace SchoolManagement.Application.Students.DTOs;

public class StudentResponseDto
{
    public Guid Id { get; set; }

    public string StudentCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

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
     public string? NationalIdNumber { get; set; }
    public AdmissionType AdmissionType { get; set; }

    // Academic Information
    public DateOnly AdmissionDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    

    // Concurrency version
    public uint Version { get; set; }

    public List<LinkDto> Links { get; set; } = new();
}