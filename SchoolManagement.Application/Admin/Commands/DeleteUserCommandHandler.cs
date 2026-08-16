using MediatR;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Interfaces;
namespace SchoolManagement.Application.Admin.Commands;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand,bool>
{
    

    private readonly IIdentityService _identityService;
    public DeleteUserCommandHandler(IIdentityService identityService)
    {
        _identityService=identityService;
    }

    public async Task<bool> Handle(DeleteUserCommand request,CancellationToken cancellationToken)
    {
        return await _identityService.DeleteUserAsync(request.userId,cancellationToken);
    }
}