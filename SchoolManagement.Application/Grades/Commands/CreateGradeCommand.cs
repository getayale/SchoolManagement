using MediatR;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Grades.Commands;

public record CreateGradeCommand(
    int Level,
    string Name
) : IRequest<GradeResponseDto>;