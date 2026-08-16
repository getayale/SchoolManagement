using MediatR;
using SchoolManagement.Application.Admin.DTOs;

namespace SchoolManagement.Application.Admin.Queries;

public record GetUserByIdQuery(Guid userId) : IRequest<AdminUserDto?>;