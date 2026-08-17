using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Application.Admin.Commands;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Admin.Queries;

using SchoolManagement.Application.Common.Models;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles ="Admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator=mediator;
    }

 [HttpGet("users")]
public async Task<ActionResult<PagedResult<AdminUserDto>>> GetUsers(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search=null,
    [FromQuery] string? role=null,
     [FromQuery] string? sortBy = null,
    [FromQuery] string? sortOrder = "asc",
    CancellationToken cancellationToken = default)
{
    var result = await _mediator.Send(
        new GetUsersQuery(page, pageSize,search,role,sortBy,sortOrder),
        cancellationToken);

    return Ok(result);
} 

    [HttpGet("{id:guid}")]

    public async Task<ActionResult<AdminUserDto?>> GetUser(Guid id,CancellationToken cancellationToken)
    {
        var user=await _mediator.Send(new GetUserByIdQuery(id),cancellationToken);

        if(user is null)
          return NotFound();

        return Ok(user);  
    }
    


 [HttpPost("users")]
public async Task<ActionResult<AdminUserDto>> CreateUser(
    CreateUserDto dto,
    CancellationToken cancellationToken)
{
    try
    {
        var user = await _mediator.Send(
            new CreateUserCommand(dto),
            cancellationToken);

        return CreatedAtAction(
            nameof(GetUser),
            new { id = user.Id },
            user);
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new
        {
            message = ex.Message
        });
    }
}



[HttpPut("users/{id:guid}")]
public async Task<ActionResult<AdminUserDto?>> UpdateUser(Guid id,UpdateUserDto dto,CancellationToken cancellationToken)
    {
     var user=await _mediator.Send(new UpdateUserCommand(id,dto),cancellationToken);
     if(user is null)
     return NotFound();

     return Ok(user);

    }
    [HttpDelete("users/{id:guid}")]

    public async Task<IActionResult> DeleteUser(Guid id,CancellationToken cancellationToken)
    {
        var deleted =await _mediator.Send(new DeleteUserCommand(id),cancellationToken);
        if(!deleted)
        return NotFound();

        return NoContent();
    }

}