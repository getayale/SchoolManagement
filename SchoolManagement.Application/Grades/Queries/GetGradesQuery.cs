using MediatR;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Queries;

public record GetGradesQuery(
    bool ActiveOnly = false
) : IRequest<IReadOnlyList<GradeResponseDto>>;