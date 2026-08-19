using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;

namespace SchoolManagement.Application.AcademicYears.Commands;

public record UpdateAcademicYearCommand(
    Guid Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate
) : IRequest<AcademicYearResponseDto?>;