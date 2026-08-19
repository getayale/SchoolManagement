using SchoolManagement.Domain.Entities.Enums;

namespace SchoolManagement.Application.Students.DTOs;

public class StudentDocumentResponseDto
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public StudentDocumentType DocumentType { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DateTime UploadedAt { get; set; }

    public string FileUrl { get; set; } = string.Empty;
}