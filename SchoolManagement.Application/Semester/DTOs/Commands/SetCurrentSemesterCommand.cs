using MediatR;

namespace SchoolManagement.Application.Semesters.Commands;

public record SetCurrentSemesterCommand(
    Guid Id
) : IRequest<bool>;