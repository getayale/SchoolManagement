using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Semesters.Commands;

public class DeleteSemesterCommandHandler
    : IRequestHandler<
        DeleteSemesterCommand,
        bool>
{
    private readonly ISemesterService _semesterService;

    public DeleteSemesterCommandHandler(
        ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    public async Task<bool> Handle(
        DeleteSemesterCommand request,
        CancellationToken cancellationToken)
    {
        return await _semesterService.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}