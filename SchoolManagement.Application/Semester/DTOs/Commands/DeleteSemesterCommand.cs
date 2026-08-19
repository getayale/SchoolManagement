using MediatR;

namespace SchoolManagement.Application.Semesters.Commands;

public record DeleteSemesterCommand(
    Guid Id
) : IRequest<bool>;