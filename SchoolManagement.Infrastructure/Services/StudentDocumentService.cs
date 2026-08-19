using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Students.DTOs;
using SchoolManagement.Domain.Entities.Enums;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class StudentDocumentService : IStudentDocumentService
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    {
        ".pdf",
        ".jpg",
        ".jpeg",
        ".png"
    };

    private static readonly string[] AllowedContentTypes =
    {
        "application/pdf",
        "image/jpeg",
        "image/png"
    };

    private readonly SchoolManagementDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public StudentDocumentService(
        SchoolManagementDbContext context,
        IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<StudentDocumentResponseDto> UploadAsync(
        Guid studentId,
        UploadStudentDocumentRequest request,
        Guid? uploadedBy,
        CancellationToken cancellationToken = default)
    {
        ValidateFile(request);

        var student = await _context.Students
            .FirstOrDefaultAsync(
                s => s.Id == studentId,
                cancellationToken);

        if (student is null)
        {
            throw new KeyNotFoundException(
                "Student not found.");
        }

        var folder =
            $"students/{studentId}";

        var filePath =
            await _fileStorageService.SaveAsync(
                request.File,
                folder,
                cancellationToken);

        var document = new StudentDocument
        {
            Id = Guid.NewGuid(),

            StudentId = studentId,

            DocumentType =
                request.DocumentType,

            FileName =
                request.File.FileName,

            ContentType =
                request.File.ContentType,

            FileSize =
                request.File.Length,

            FilePath =
                filePath,

            UploadedAt =
                DateTime.UtcNow,

            UploadedBy =
                uploadedBy
        };

        _context.StudentDocuments.Add(document);

        await _context.SaveChangesAsync(
            cancellationToken);

        return new StudentDocumentResponseDto
        {
            Id = document.Id,

            StudentId =
                document.StudentId,

            DocumentType =
                document.DocumentType,

            FileName =
                document.FileName,

            ContentType =
                document.ContentType,

            FileSize =
                document.FileSize,

            UploadedAt =
                document.UploadedAt,

            FileUrl =
                document.FilePath
        };
    }

    private static void ValidateFile(
        UploadStudentDocumentRequest request)
    {
        if (request.File is null)
        {
            throw new ArgumentException(
                "A file is required.");
        }

        if (request.File.Length == 0)
        {
            throw new ArgumentException(
                "The uploaded file is empty.");
        }

        if (request.File.Length > MaxFileSize)
        {
            throw new ArgumentException(
                "The maximum file size is 5 MB.");
        }

        var extension =
            Path.GetExtension(
                request.File.FileName)
            .ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException(
                "Invalid file extension. " +
                "Allowed files are PDF, JPG, JPEG and PNG.");
        }

        var contentType =
            request.File.ContentType
                .ToLowerInvariant();

        if (!AllowedContentTypes.Contains(
                contentType))
        {
            throw new ArgumentException(
                "Invalid file type. " +
                "Allowed files are PDF, JPG, JPEG and PNG.");
        }

        if (request.DocumentType ==
            StudentDocumentType.Photo)
        {
            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                throw new ArgumentException(
                    "Student photo must be JPG, JPEG or PNG.");
            }

            if (contentType != "image/jpeg" &&
                contentType != "image/png")
            {
                throw new ArgumentException(
                    "Student photo must be a JPEG or PNG image.");
            }
        }
    }
}