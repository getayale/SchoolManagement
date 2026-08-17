using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Infrastructure.Identity;
using SchoolManagement.Application.Common.Models;

namespace SchoolManagement.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

  
    // GET ALL USERS
   
public async Task<PagedResult<AdminUserDto>> GetUsersAsync(
    int page,
    int pageSize,
    string? search,
    string? role,
     string? sortBy,
    string? sortOrder,
    CancellationToken cancellationToken)
{
    if (page < 1)
        page = 1;

    if (pageSize < 1)
        pageSize = 10;

    if (pageSize > 50)
        pageSize = 50;

    var query = _userManager.Users.AsQueryable();

    // Search
    if (!string.IsNullOrWhiteSpace(search))
    {
        search = search.Trim();

        query = query.Where(u =>
            u.FirstName.Contains(search) ||
            u.LastName.Contains(search) ||
            u.Email!.Contains(search));
    }

    // Role filtering
    if (!string.IsNullOrWhiteSpace(role))
    {
        var userIdsInRole = await _userManager
            .GetUsersInRoleAsync(role);

        var roleUserIds = userIdsInRole
            .Select(u => u.Id)
            .ToList();

        query = query.Where(u =>
            roleUserIds.Contains(u.Id));
    }

    // Sorting
var sortField = sortBy?.Trim().ToLower();
var descending = sortOrder?.Trim().ToLower() == "desc";

query = sortField switch
{
    "firstname" => descending
        ? query.OrderByDescending(u => u.FirstName)
        : query.OrderBy(u => u.FirstName),

    "lastname" => descending
        ? query.OrderByDescending(u => u.LastName)
        : query.OrderBy(u => u.LastName),

    "email" => descending
        ? query.OrderByDescending(u => u.Email)
        : query.OrderBy(u => u.Email),

    _ => query.OrderBy(u => u.Email)
};



    var totalCount = await query.CountAsync(
        cancellationToken);

    var users = await query
        .OrderBy(u => u.Email)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);

    var result = new List<AdminUserDto>();

    foreach (var user in users)
    {
        var roles = await _userManager.GetRolesAsync(user);

       result.Add(new AdminUserDto
{
    Id = user.Id,
    FirstName = user.FirstName,
    LastName = user.LastName,
    Email = user.Email ?? string.Empty,
    Role = roles.FirstOrDefault() ?? string.Empty,

    Links = new List<LinkDto>
    {
        new LinkDto
        {
            Rel = "self",
            Href = $"/api/admin/users/{user.Id}",
            Method = "GET"
        },

        new LinkDto
        {
            Rel = "update",
            Href = $"/api/admin/users/{user.Id}",
            Method = "PUT"
        },

        new LinkDto
        {
            Rel = "delete",
            Href = $"/api/admin/users/{user.Id}",
            Method = "DELETE"
        }
    }
});
    }

    return new PagedResult<AdminUserDto>
    {
        Items = result,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
    };
}


    // GET USER BY ID
  

   public async Task<AdminUserDto?> GetUserByIdAsync(
    Guid userId,
    CancellationToken cancellationToken)
{
    var user = await _userManager.FindByIdAsync(
        userId.ToString());

    if (user is null)
        return null;

    var roles = await _userManager.GetRolesAsync(user);

    return new AdminUserDto
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email ?? string.Empty,
        Role = roles.FirstOrDefault() ?? string.Empty
    };
}


  
    // CREATE USER
    

    public async Task<AdminUserDto> CreateUserAsync(
        CreateUserDto dto,
        CancellationToken cancellationToken)
    {


        var existingUser=await _userManager.FindByEmailAsync(dto.Email);

         if (existingUser is not null)
    {
        throw new InvalidOperationException(
            "A user with this email already exists.");
    }
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            UserName = dto.Email
        };

        // Create user
        var createResult = await _userManager.CreateAsync(
            user,
            dto.Password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                createResult.Errors.Select(e => e.Description));

            throw new InvalidOperationException(errors);
        }

        // Add role
        var roleResult = await _userManager.AddToRoleAsync(
            user,
            dto.Role);

        if (!roleResult.Succeeded)
        {
            // Roll back user creation if role assignment fails
            await _userManager.DeleteAsync(user);

            var errors = string.Join(
                "; ",
                roleResult.Errors.Select(e => e.Description));

            throw new InvalidOperationException(errors);
        }

        return new AdminUserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            Role = dto.Role
        };
    }


    
    // UPDATE USER
  

    public async Task<AdminUserDto?> UpdateUserAsync(
        Guid userId,
        UpdateUserDto dto,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user is null)
            return null;

        // Update basic information
        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;

        if (!string.Equals(
                user.Email,
                dto.Email,
                StringComparison.OrdinalIgnoreCase))
        {
            user.Email = dto.Email;
            user.UserName = dto.Email;
        }

        // Save user changes
        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                updateResult.Errors.Select(e => e.Description));

            throw new InvalidOperationException(errors);
        }

        // Get current roles
        var currentRoles =
            await _userManager.GetRolesAsync(user);

        // Update role only when a new role was supplied
        if (!string.IsNullOrWhiteSpace(dto.Role) &&
            !currentRoles.Contains(dto.Role))
        {
            // Remove existing roles
            if (currentRoles.Count > 0)
            {
                var removeResult =
                    await _userManager.RemoveFromRolesAsync(
                        user,
                        currentRoles);

                if (!removeResult.Succeeded)
                {
                    var errors = string.Join(
                        "; ",
                        removeResult.Errors.Select(
                            e => e.Description));

                    throw new InvalidOperationException(errors);
                }
            }

            // Add new role
            var addResult =
                await _userManager.AddToRoleAsync(
                    user,
                    dto.Role);

            if (!addResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    addResult.Errors.Select(
                        e => e.Description));

                throw new InvalidOperationException(errors);
            }
        }

        // Get final role
        var roles = await _userManager.GetRolesAsync(user);

        return new AdminUserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? string.Empty
        };
    }


    
    // DELETE USER
  

    public async Task<bool> DeleteUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user is null)
            return false;

        var result = await _userManager.DeleteAsync(user);

        return result.Succeeded;
    }
}