using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Admin.Queries;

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

  public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var users=await _mediator.Send(new GetUsersQuery(),cancellationToken);

        return Ok(users);
        
    }  

    [HttpGet("{id:guid}")]

    public async Task<ActionResult<AdminUserDto?>> GetUser(Guid id,CancellationToken cancellationToken)
    {
        var user=await _mediator.Send(new GetUserByIdQuery(id),cancellationToken);

        if(user is null)
          return NotFound();

        return Ok(user);  
    }
    

}