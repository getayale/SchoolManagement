using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Common.Interfaces;

public interface IStudentDocumentService
{
    Task<StudentDocumentResponseDto> UploadAsync(
        Guid studentId,
        UploadStudentDocumentRequest request,
        Guid? uploadedBy,
        CancellationToken cancellationToken = default);
}