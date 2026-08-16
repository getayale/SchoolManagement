using MediatR;
using SchoolManagement.Application.Admin.Commands;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Interfaces;

public class CreaterUserCommandHandler:IRequestHandler<CreaterUserCommand,AdminUserDto>
{
    private readonly IIdentityService _identityService;
    public CreaterUserCommandHandler(IIdentityService identityService)
    {
        _identityService=identityService;
    }
public async Task<AdminUserDto> Handle(CreaterUserCommand requset,CancellationToken cancellationToken)
    {
        return await _identityService.CreateUserAsync(requset.User,cancellationToken);
    }
}