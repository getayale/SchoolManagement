using MediatR;

namespace SchoolManagement.Application.AcademicYears.Commands;

public record SetAcademicYearActiveCommand(
    Guid Id,
    bool IsActive
) : IRequest<bool>;