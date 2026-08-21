using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Commands;

public class UpdateGradeCommandHandler
    : IRequestHandler<
        UpdateGradeCommand,
        GradeResponseDto?>
{
    private readonly IGradeService _gradeService;

    public UpdateGradeCommandHandler(
        IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    public async Task<GradeResponseDto?> Handle(
        UpdateGradeCommand request,
        CancellationToken cancellationToken)
    {
        return await _gradeService.UpdateAsync(
            request.Id,
            request,
            cancellationToken);
    }
}