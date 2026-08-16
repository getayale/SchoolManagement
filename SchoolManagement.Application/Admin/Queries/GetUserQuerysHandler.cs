using MediatR;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Admin.Queries;

public class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, List<AdminUserDto>>
{
    private readonly IIdentityService _identityService;

    public GetUsersQueryHandler(
        IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<List<AdminUserDto>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        return await _identityService.GetUsersAsync(
            cancellationToken);
    }
}