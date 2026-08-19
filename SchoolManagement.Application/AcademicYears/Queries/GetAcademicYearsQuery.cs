using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;

namespace SchoolManagement.Application.AcademicYears.Queries;

public record GetAcademicYearsQuery
    : IRequest<IReadOnlyList<AcademicYearResponseDto>>;