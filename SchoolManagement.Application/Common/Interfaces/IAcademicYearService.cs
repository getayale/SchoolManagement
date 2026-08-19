using SchoolManagement.Application.AcademicYears.Commands;
using SchoolManagement.Application.AcademicYears.DTOs;

namespace SchoolManagement.Application.Common.Interfaces;

public interface IAcademicYearService
{
    Task<AcademicYearResponseDto> CreateAsync(
        CreateAcademicYearCommand request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AcademicYearResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<AcademicYearResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AcademicYearResponseDto?> UpdateAsync(
        Guid id,
        UpdateAcademicYearCommand request,
        CancellationToken cancellationToken = default);

    Task<bool> SetCurrentAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> SetActiveAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}