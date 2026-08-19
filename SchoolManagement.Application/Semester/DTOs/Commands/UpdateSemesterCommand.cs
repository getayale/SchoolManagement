using MediatR;
using SchoolManagement.Application.Semesters.DTOs;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Application.Semesters.Commands;

public record UpdateSemesterCommand(
    Guid Id,
    SemesterType Type
) : IRequest<SemesterResponseDto?>;