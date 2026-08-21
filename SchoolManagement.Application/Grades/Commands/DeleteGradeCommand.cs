using MediatR;

namespace SchoolManagement.Application.Grades.Commands;

public record DeleteGradeCommand(
    Guid Id
) : IRequest<bool>;