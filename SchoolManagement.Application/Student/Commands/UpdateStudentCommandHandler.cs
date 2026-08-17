using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Commands;

public class UpdateStudentCommandHandler
    : IRequestHandler<
        UpdateStudentCommand,
        StudentResponseDto?>
{
    private readonly IStudentService _studentService;

    public UpdateStudentCommandHandler(
        IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<StudentResponseDto?> Handle(
        UpdateStudentCommand request,
        CancellationToken cancellationToken)
    {
        return await _studentService.UpdateAsync(
            request.Id,
            request.Dto,
             request.Version,
            cancellationToken);
    }
}