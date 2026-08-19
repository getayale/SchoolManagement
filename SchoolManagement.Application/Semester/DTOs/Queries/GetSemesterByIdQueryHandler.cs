using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Application.Semesters.Queries;

public class GetSemesterByIdQueryHandler
    : IRequestHandler<
        GetSemesterByIdQuery,
        SemesterResponseDto?>
{
    private readonly ISemesterService _semesterService;

    public GetSemesterByIdQueryHandler(
        ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    public async Task<SemesterResponseDto?> Handle(
        GetSemesterByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _semesterService.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}