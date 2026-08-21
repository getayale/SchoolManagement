using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;

namespace SchoolManagement.Application.AcademicYears.Commands;

public record UpdateAcademicYearCommand(
    Guid Id,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate
) : IRequest<AcademicYearResponseDto?>;