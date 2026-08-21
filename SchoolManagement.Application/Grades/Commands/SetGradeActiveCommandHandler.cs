using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Grades.Commands;

public class SetGradeActiveCommandHandler
    : IRequestHandler<
        SetGradeActiveCommand,
        bool>
{
    private readonly IGradeService _gradeService;

    public SetGradeActiveCommandHandler(
        IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    public async Task<bool> Handle(
        SetGradeActiveCommand request,
        CancellationToken cancellationToken)
    {
        return await _gradeService.SetActiveAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }
}