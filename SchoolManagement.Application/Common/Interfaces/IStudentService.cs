using SchoolManagement.Application.Students.DTOs;
using SchoolManagement.Application.Common.Models;

namespace SchoolManagement.Application.Common.Interfaces;

public interface IStudentService
{
    Task<StudentResponseDto> CreateAsync(
        CreateStudentDto dto,
        CancellationToken cancellationToken);

    Task<StudentResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<PagedResult<StudentResponseDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        string? sortOrder,
        CancellationToken cancellationToken);

    Task<StudentResponseDto?> UpdateAsync(
        Guid id,
        UpdateStudentDto dto,
uint version,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken);
}