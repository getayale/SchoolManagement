using MediatR;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Common.Models;

namespace SchoolManagement.Application.Admin.Queries;

public record GetUsersQuery (int Page=1,int PageSize=10,string?
 Search=null,string? Role=null,  string? SortBy = null,
    string? SortOrder = "asc")
: IRequest<PagedResult<AdminUserDto>>;