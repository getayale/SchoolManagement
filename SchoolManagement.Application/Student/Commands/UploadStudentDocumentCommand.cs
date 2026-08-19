using MediatR;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Commands;

public record UploadStudentDocumentCommand(
    Guid StudentId,
    UploadStudentDocumentRequest Request,
    Guid? UploadedBy
) : IRequest<StudentDocumentResponseDto>;