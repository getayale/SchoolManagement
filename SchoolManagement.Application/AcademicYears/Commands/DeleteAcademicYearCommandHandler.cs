using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.AcademicYears.Commands;

public class DeleteAcademicYearCommandHandler
    : IRequestHandler<DeleteAcademicYearCommand, bool>
{
    private readonly IAcademicYearService _academicYearService;

    public DeleteAcademicYearCommandHandler(
        IAcademicYearService academicYearService)
    {
        _academicYearService = academicYearService;
    }

    public async Task<bool> Handle(
        DeleteAcademicYearCommand request,
        CancellationToken cancellationToken)
    {
        return await _academicYearService.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}