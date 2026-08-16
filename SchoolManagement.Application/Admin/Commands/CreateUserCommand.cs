using MediatR;
using System.Net;
using SchoolManagement.Application.Admin.DTOs;
namespace SchoolManagement.Application.Admin.Commands;

public record CreaterUserCommand(CreateUserDto User):IRequest<AdminUserDto>;