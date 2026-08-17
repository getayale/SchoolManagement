using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Common.Models;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Queries;

public class GetStudentsQueryHandler
    : IRequestHandler<
        GetStudentsQuery,
        PagedResult<StudentResponseDto>>
{
    private readonly IStudentService _studentService;

    public GetStudentsQueryHandler(
        IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<PagedResult<StudentResponseDto>> Handle(
        GetStudentsQuery request,
        CancellationToken cancellationToken)
    {
        return await _studentService.GetAllAsync(
            request.Page,
            request.PageSize,
            request.Search,
            request.SortBy,
            request.SortOrder,
            cancellationToken);
    }
}