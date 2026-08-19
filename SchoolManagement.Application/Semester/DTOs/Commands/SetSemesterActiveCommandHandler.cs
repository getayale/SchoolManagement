using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Semesters.Commands;

public class SetSemesterActiveCommandHandler
    : IRequestHandler<
        SetSemesterActiveCommand,
        bool>
{
    private readonly ISemesterService _semesterService;

    public SetSemesterActiveCommandHandler(
        ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    public async Task<bool> Handle(
        SetSemesterActiveCommand request,
        CancellationToken cancellationToken)
    {
        return await _semesterService.SetActiveAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }
}