using MediatR;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Application.Semesters.Queries;

public record GetSemesterByIdQuery(
    Guid Id
) : IRequest<SemesterResponseDto?>;