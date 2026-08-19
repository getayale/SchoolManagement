using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.AcademicYears.Commands;

public class UpdateAcademicYearCommandHandler
    : IRequestHandler<
        UpdateAcademicYearCommand,
        AcademicYearResponseDto?>
{
    private readonly IAcademicYearService _service;

    public UpdateAcademicYearCommandHandler(
        IAcademicYearService service)
    {
        _service = service;
    }

    public async Task<AcademicYearResponseDto?> Handle(
        UpdateAcademicYearCommand request,
        CancellationToken cancellationToken)
    {
        return await _service.UpdateAsync(
            request.Id,
            request,
            cancellationToken);
    }
}