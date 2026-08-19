using MediatR;
using SchoolManagement.Application.Semesters.DTOs;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Application.Semesters.Commands;

public record CreateSemesterCommand(
    Guid AcademicYearId,
    SemesterType Type
) : IRequest<SemesterResponseDto>;