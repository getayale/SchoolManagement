using MediatR;
using SchoolManagement.Application.Common.Models;
using SchoolManagement.Application.Students.DTOs;

namespace SchoolManagement.Application.Students.Queries;

public record GetStudentsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    string? SortBy = null,
    string? SortOrder = "asc"
) : IRequest<PagedResult<StudentResponseDto>>;