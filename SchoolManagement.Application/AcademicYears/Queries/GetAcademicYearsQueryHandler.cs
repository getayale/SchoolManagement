using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.AcademicYears.Queries;

public class GetAcademicYearsQueryHandler
    : IRequestHandler<
        GetAcademicYearsQuery,
        IReadOnlyList<AcademicYearResponseDto>>
{
    private readonly IAcademicYearService _service;

    public GetAcademicYearsQueryHandler(
        IAcademicYearService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<AcademicYearResponseDto>> Handle(
        GetAcademicYearsQuery request,
        CancellationToken cancellationToken)
    {
        return await _service.GetAllAsync(
            cancellationToken);
    }
}