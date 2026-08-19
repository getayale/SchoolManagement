using MediatR;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Application.Semesters.Queries;

public record GetSemestersQuery(
    Guid? AcademicYearId = null
) : IRequest<IReadOnlyList<SemesterResponseDto>>;