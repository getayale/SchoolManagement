using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;

namespace SchoolManagement.Application.AcademicYears.Queries;

public record GetAcademicYearByIdQuery(
    Guid Id
) : IRequest<AcademicYearResponseDto?>;