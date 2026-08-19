using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.AcademicYears.Commands;

public class CreateAcademicYearCommandHandler
    : IRequestHandler<
        CreateAcademicYearCommand,
        AcademicYearResponseDto>
{
    private readonly IAcademicYearService _academicYearService;

    public CreateAcademicYearCommandHandler(
        IAcademicYearService academicYearService)
    {
        _academicYearService = academicYearService;
    }

    public async Task<AcademicYearResponseDto> Handle(
        CreateAcademicYearCommand request,
        CancellationToken cancellationToken)
    {
        return await _academicYearService.CreateAsync(
            request,
            cancellationToken);
    }
}