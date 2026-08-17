using MediatR;
using SchoolManagement.Application.Admin.Commands;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Interfaces;

public class CreateUserCommandHandler:IRequestHandler<CreateUserCommand,AdminUserDto>
{
    private readonly IIdentityService _identityService;
    public CreateUserCommandHandler(IIdentityService identityService)
    {
        _identityService=identityService;
    }
public async Task<AdminUserDto> Handle(CreateUserCommand requset,CancellationToken cancellationToken)
    {
        return await _identityService.CreateUserAsync(requset.User,cancellationToken);
    }
}