using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.AcademicYears.Commands;

public class SetAcademicYearActiveCommandHandler
    : IRequestHandler<SetAcademicYearActiveCommand, bool>
{
    private readonly IAcademicYearService _academicYearService;

    public SetAcademicYearActiveCommandHandler(
        IAcademicYearService academicYearService)
    {
        _academicYearService = academicYearService;
    }

    public async Task<bool> Handle(
        SetAcademicYearActiveCommand request,
        CancellationToken cancellationToken)
    {
        return await _academicYearService.SetActiveAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }
}