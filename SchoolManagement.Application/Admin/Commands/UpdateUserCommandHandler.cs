using MediatR;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Admin.Queries;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Admin.Commands;
public class UpdateUserCommandHandler:IRequestHandler<UpdateUserCommand,AdminUserDto?>
{
    private readonly IIdentityService _identityService;

    public UpdateUserCommandHandler(IIdentityService identityService)
    {
        _identityService=identityService;
    }

    public async Task<AdminUserDto?> Handle(UpdateUserCommand request,CancellationToken cancellationToken)
    {
        return await _identityService.UpdateUserAsync(request.userId,request.User,cancellationToken);
    }
}