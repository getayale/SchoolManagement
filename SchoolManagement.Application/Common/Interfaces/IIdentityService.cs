using SchoolManagement.Application.Admin.DTOs;

namespace SchoolManagement.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<AdminUserDto> CreateUserAsync(
        CreateUserDto dto,
        CancellationToken cancellationToken);

    Task<List<AdminUserDto>> GetUsersAsync(
        CancellationToken cancellationToken);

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