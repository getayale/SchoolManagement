using MediatR;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Common.Models;

namespace SchoolManagement.Application.Admin.Queries;

public class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, PagedResult<AdminUserDto>>
{
    private readonly IIdentityService _identityService;

    public GetUsersQueryHandler(
        IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<PagedResult<AdminUserDto>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        return await _identityService.GetUsersAsync(
            request.Page,
            request.PageSize,
            request.Search,
            request.Role,
            request.SortBy,
            request.SortOrder,
            cancellationToken);
    }
}