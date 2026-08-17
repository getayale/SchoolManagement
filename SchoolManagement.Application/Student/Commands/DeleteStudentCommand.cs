using MediatR;

namespace SchoolManagement.Application.Students.Commands;

public record DeleteStudentCommand(
    Guid Id
) : IRequest<bool>;