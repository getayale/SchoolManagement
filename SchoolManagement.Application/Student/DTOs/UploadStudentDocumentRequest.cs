using Microsoft.AspNetCore.Http;
using SchoolManagement.Domain.Entities.Enums;

namespace SchoolManagement.Application.Students.DTOs;

public class UploadStudentDocumentRequest
{
    public StudentDocumentType DocumentType { get; set; }

    public IFormFile File { get; set; } = null!;
}