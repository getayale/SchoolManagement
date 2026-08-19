using MediatR;

namespace SchoolManagement.Application.AcademicYears.Commands;

public record SetCurrentAcademicYearCommand(
    Guid Id
) : IRequest<bool>;