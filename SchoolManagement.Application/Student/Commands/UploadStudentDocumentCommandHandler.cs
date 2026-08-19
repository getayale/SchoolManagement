using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Commands;

public class UploadStudentDocumentCommandHandler
    : IRequestHandler<
        UploadStudentDocumentCommand,
        StudentDocumentResponseDto>
{
    private readonly IStudentDocumentService _studentDocumentService;

    public UploadStudentDocumentCommandHandler(
        IStudentDocumentService studentDocumentService)
    {
        _studentDocumentService = studentDocumentService;
    }

    public async Task<StudentDocumentResponseDto> Handle(
        UploadStudentDocumentCommand request,
        CancellationToken cancellationToken)
    {
        return await _studentDocumentService.UploadAsync(
            request.StudentId,
            request.Request,
            request.UploadedBy,
            cancellationToken);
    }
}