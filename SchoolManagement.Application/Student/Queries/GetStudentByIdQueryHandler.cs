using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Queries;

public class GetStudentByIdQueryHandler
    : IRequestHandler<
        GetStudentByIdQuery,
        StudentResponseDto?>
{
    private readonly IStudentService _studentService;

    public GetStudentByIdQueryHandler(
        IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<StudentResponseDto?> Handle(
        GetStudentByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _studentService.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}