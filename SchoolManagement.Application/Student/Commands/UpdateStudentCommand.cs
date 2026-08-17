using MediatR;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Commands;

public record UpdateStudentCommand(
    Guid Id,
    UpdateStudentDto Dto, uint Version
) : IRequest<StudentResponseDto?>;