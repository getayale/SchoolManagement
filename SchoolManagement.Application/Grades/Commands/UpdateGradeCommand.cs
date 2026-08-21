using MediatR;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Commands;

public record UpdateGradeCommand(
    Guid Id,
    int Level,
    string Name
) : IRequest<GradeResponseDto?>;