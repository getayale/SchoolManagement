using MediatR;

namespace SchoolManagement.Application.AcademicYears.Commands;

public record DeleteAcademicYearCommand(
    Guid Id
) : IRequest<bool>;