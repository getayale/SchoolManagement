using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Commands;

public class CreateStudentCommandHandler
    : IRequestHandler<CreateStudentCommand, StudentResponseDto>
{
    private readonly IStudentService _studentService;

    public CreateStudentCommandHandler(
        IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<StudentResponseDto> Handle(
        CreateStudentCommand request,
        CancellationToken cancellationToken)
    {
        return await _studentService.CreateAsync(
            request.Dto,
            cancellationToken);
    }
}