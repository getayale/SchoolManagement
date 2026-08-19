using MediatR;

namespace SchoolManagement.Application.Semesters.Commands;

public record SetSemesterActiveCommand(
    Guid Id,
    bool IsActive
) : IRequest<bool>;