using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Semesters.Commands;

public class SetCurrentSemesterCommandHandler
    : IRequestHandler<
        SetCurrentSemesterCommand,
        bool>
{
    private readonly ISemesterService _semesterService;

    public SetCurrentSemesterCommandHandler(
        ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    public async Task<bool> Handle(
        SetCurrentSemesterCommand request,
        CancellationToken cancellationToken)
    {
        return await _semesterService.SetCurrentAsync(
            request.Id,
            cancellationToken);
    }
}