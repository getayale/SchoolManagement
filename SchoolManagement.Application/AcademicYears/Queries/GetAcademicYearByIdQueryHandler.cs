using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.AcademicYears.Queries;

public class GetAcademicYearByIdQueryHandler
    : IRequestHandler<
        GetAcademicYearByIdQuery,
        AcademicYearResponseDto?>
{
    private readonly IAcademicYearService _service;

    public GetAcademicYearByIdQueryHandler(
        IAcademicYearService service)
    {
        _service = service;
    }

    public async Task<AcademicYearResponseDto?> Handle(
        GetAcademicYearByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _service.GetByIdAsync(
            request.Id,
            cancellationToken);
    }
}