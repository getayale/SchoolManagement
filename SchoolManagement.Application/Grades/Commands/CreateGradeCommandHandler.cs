using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Commands;

public class CreateGradeCommandHandler
    : IRequestHandler<
        CreateGradeCommand,
        GradeResponseDto>
{
    private readonly IGradeService _gradeService;

    public CreateGradeCommandHandler(
        IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    public async Task<GradeResponseDto> Handle(
        CreateGradeCommand request,
        CancellationToken cancellationToken)
    {
        return await _gradeService.CreateAsync(
            request,
            cancellationToken);
    }
}