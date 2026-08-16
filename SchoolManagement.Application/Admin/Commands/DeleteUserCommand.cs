using MediatR;
using SchoolManagement.Application.Admin.DTOs;
namespace SchoolManagement.Application.Admin.Commands;

public record DeleteUserCommand(Guid userId):IRequest<bool>;