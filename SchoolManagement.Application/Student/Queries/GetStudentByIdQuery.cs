using MediatR;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Queries;

public record GetStudentByIdQuery(
    Guid Id
) : IRequest<StudentResponseDto?>;