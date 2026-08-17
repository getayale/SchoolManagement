using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Models;

namespace SchoolManagement.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<AdminUserDto> CreateUserAsync(
        CreateUserDto dto,
        CancellationToken cancellationToken);

    Task<PagedResult<AdminUserDto>> GetUsersAsync(int page,int pageSize, string? search,string? role,
       string? sortBy,string? sortOrder, CancellationToken cancellationToken);

    Task<AdminUserDto?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<AdminUserDto?> UpdateUserAsync(
        Guid userId,
        UpdateUserDto dto,
        CancellationToken cancellationToken);

    Task<bool> DeleteUserAsync(
        Guid userId,
        CancellationToken cancellationToken);
}