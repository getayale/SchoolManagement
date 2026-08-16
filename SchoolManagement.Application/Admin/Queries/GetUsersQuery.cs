using MediatR;
using SchoolManagement.Application.Admin.DTOs;

namespace SchoolManagement.Application.Admin.Queries;

public record GetUsersQuery : IRequest<List<AdminUserDto>>;