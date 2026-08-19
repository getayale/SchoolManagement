using SchoolManagement.Application.Semesters.Commands;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Application.Common.Interfaces;

public interface ISemesterService
{
    Task<SemesterResponseDto> CreateAsync(
        CreateSemesterCommand request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SemesterResponseDto>> GetAllAsync(
        Guid? academicYearId = null,
        CancellationToken cancellationToken = default);

    Task<SemesterResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<SemesterResponseDto?> UpdateAsync(
        Guid id,
        UpdateSemesterCommand request,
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