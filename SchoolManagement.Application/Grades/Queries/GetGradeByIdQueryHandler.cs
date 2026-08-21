using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Queries;

public class GetGradeByIdQueryHandler
    : IRequestHandler<
        GetGradeByIdQuery,
        GradeResponseDto?>
{
    private readonly IGradeService _gradeService;

    public GetGradeByIdQueryHandler(
        IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    public async Task<GradeResponseDto?> Handle(
        GetGradeByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _gradeService.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}