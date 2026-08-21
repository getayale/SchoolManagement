using SchoolManagement.Application.Grades.Commands;
using SchoolManagement.Application.Grades.DTOs;

namespace SchoolManagement.Application.Common.Interfaces;

public interface IGradeService
{
    Task<GradeResponseDto> CreateAsync(
        CreateGradeCommand request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GradeResponseDto>> GetAllAsync(
        bool activeOnly = false,
        CancellationToken cancellationToken = default);

    Task<GradeResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<GradeResponseDto?> UpdateAsync(
        Guid id,
        UpdateGradeCommand request,
        CancellationToken cancellationToken = default);

    Task<bool> SetActiveAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}