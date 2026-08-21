using MediatR;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Queries;

public record GetGradeByIdQuery(
    Guid Id
) : IRequest<GradeResponseDto?>;