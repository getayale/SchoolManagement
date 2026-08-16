using MediatR;
using SchoolManagement.Application.Admin.DTOs;
namespace SchoolManagement.Application.Admin.Commands;

public record UpdateUserCommand(
    Guid userId,
    UpdateUserDto User
) : IRequest<AdminUserDto?>;