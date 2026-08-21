using MediatR;

namespace SchoolManagement.Application.Grades.Commands;

public record SetGradeActiveCommand(
    Guid Id,
    bool IsActive
) : IRequest<bool>;