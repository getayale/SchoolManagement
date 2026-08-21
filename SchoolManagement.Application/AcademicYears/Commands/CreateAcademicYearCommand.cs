using MediatR;
using SchoolManagement.Application.AcademicYears.DTOs;

namespace SchoolManagement.Application.AcademicYears.Commands;

public record CreateAcademicYearCommand(
    string Name,
    DateOnly StartDate,
    DateOnly EndDate
) : IRequest<AcademicYearResponseDto>;