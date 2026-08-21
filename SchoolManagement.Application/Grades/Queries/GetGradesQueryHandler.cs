using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Queries;

public class GetGradesQueryHandler
    : IRequestHandler<
        GetGradesQuery,
        IReadOnlyList<GradeResponseDto>>
{
    private readonly IGradeService _gradeService;

    public GetGradesQueryHandler(
        IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    public async Task<IReadOnlyList<GradeResponseDto>> Handle(
        GetGradesQuery request,
        CancellationToken cancellationToken)
    {
        return await _gradeService.GetAllAsync(
            request.ActiveOnly,
            cancellationToken);
    }
}