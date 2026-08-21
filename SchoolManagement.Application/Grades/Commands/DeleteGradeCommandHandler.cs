using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Grades.Commands;

public class DeleteGradeCommandHandler
    : IRequestHandler<
        DeleteGradeCommand,
        bool>
{
    private readonly IGradeService _gradeService;

    public DeleteGradeCommandHandler(
        IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    public async Task<bool> Handle(
        DeleteGradeCommand request,
        CancellationToken cancellationToken)
    {
        return await _gradeService.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}