using MediatR;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Interfaces;
namespace SchoolManagement.Application.Admin.Queries;

public class GetUserByIdQueryHandler:IRequestHandler<GetUserByIdQuery,AdminUserDto>
{
    private readonly IIdentityService _identityService;

    public GetUserByIdQueryHandler(IIdentityService identityService)
    {
        _identityService=identityService;
    }

  public async Task<AdminUserDto?> Handle(
    GetUserByIdQuery request,
    CancellationToken cancellationToken)
{
    Console.WriteLine($"Requested User ID: {request.userId}");

    var user = await _identityService.GetUserByIdAsync(
        request.userId,
        cancellationToken);

    Console.WriteLine(
        $"User found: {user != null}");

    return user;
}
}