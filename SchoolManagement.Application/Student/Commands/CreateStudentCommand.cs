using MediatR;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Commands;

public record CreateStudentCommand(
    CreateStudentDto Dto
) : IRequest<StudentResponseDto>;