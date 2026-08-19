using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Application.Semesters.Queries;

public class GetSemestersQueryHandler
    : IRequestHandler<
        GetSemestersQuery,
        IReadOnlyList<SemesterResponseDto>>
{
    private readonly ISemesterService _semesterService;

    public GetSemestersQueryHandler(
        ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    public async Task<IReadOnlyList<SemesterResponseDto>> Handle(
        GetSemestersQuery request,
        CancellationToken cancellationToken)
    {
        return await _semesterService.GetAllAsync(
            request.AcademicYearId,
            cancellationToken);
    }
}