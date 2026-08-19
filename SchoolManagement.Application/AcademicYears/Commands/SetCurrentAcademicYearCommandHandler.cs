using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.AcademicYears.Commands;

public class SetCurrentAcademicYearCommandHandler
    : IRequestHandler<
        SetCurrentAcademicYearCommand,
        bool>
{
    private readonly IAcademicYearService _service;

    public SetCurrentAcademicYearCommandHandler(
        IAcademicYearService service)
    {
        _service = service;
    }

    public async Task<bool> Handle(
        SetCurrentAcademicYearCommand request,
        CancellationToken cancellationToken)
    {
        return await _service.SetCurrentAsync(
            request.Id,
            cancellationToken);
    }
}