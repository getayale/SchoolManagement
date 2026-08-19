using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SchoolManagement.Application.Admin.Commands;
using SchoolManagement.Application.Admin.DTOs;
using SchoolManagement.Application.Admin.Queries;

using SchoolManagement.Application.AcademicYears.Commands;
using SchoolManagement.Application.AcademicYears.DTOs;
using SchoolManagement.Application.AcademicYears.Queries;

using SchoolManagement.Application.Common.Models;
using SchoolManagement.Application.Semesters.Commands;
using SchoolManagement.Application.Semesters.Queries;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }


    // =========================================================
    // USERS
    // =========================================================

    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<AdminUserDto>>> GetUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? role = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = "asc",
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetUsersQuery(
                page,
                pageSize,
                search,
                role,
                sortBy,
                sortOrder),
            cancellationToken);

        return Ok(result);
    }


    [HttpGet("users/{id:guid}")]
    public async Task<ActionResult<AdminUserDto?>> GetUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(
            new GetUserByIdQuery(id),
            cancellationToken);

        if (user is null)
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
    public async Task<ActionResult<AdminUserDto?>> UpdateUser(
        Guid id,
        UpdateUserDto dto,
        CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(
            new UpdateUserCommand(
                id,
                dto),
            cancellationToken);

        if (user is null)
            return NotFound();

        return Ok(user);
    }


    [HttpDelete("users/{id:guid}")]
    public async Task<IActionResult> DeleteUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(
            new DeleteUserCommand(id),
            cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }


    // =========================================================
    // ACADEMIC YEARS
    // =========================================================

    [HttpGet("academic-years")]
    public async Task<
        ActionResult<IReadOnlyList<AcademicYearResponseDto>>>
        GetAcademicYears(
            CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAcademicYearsQuery(),
            cancellationToken);

        return Ok(result);
    }


    [HttpGet("academic-years/{id:guid}")]
    public async Task<
        ActionResult<AcademicYearResponseDto>>
        GetAcademicYear(
            Guid id,
            CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAcademicYearByIdQuery(id),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }


    [HttpPost("academic-years")]
    public async Task<
        ActionResult<AcademicYearResponseDto>>
        CreateAcademicYear(
            CreateAcademicYearCommand command,
            CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(
                command,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetAcademicYear),
                new { id = result.Id },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }


    [HttpPut("academic-years/{id:guid}")]
    public async Task<
        ActionResult<AcademicYearResponseDto>>
        UpdateAcademicYear(
            Guid id,
            UpdateAcademicYearCommand command,
            CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new
            {
                message = "The route ID does not match the command ID."
            });
        }

        try
        {
            var result = await _mediator.Send(
                command,
                cancellationToken);

            if (result is null)
                return NotFound();

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }


    [HttpPatch("academic-years/{id:guid}/current")]
    public async Task<IActionResult> SetCurrentAcademicYear(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(
                new SetCurrentAcademicYearCommand(id),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }


    [HttpPatch("academic-years/{id:guid}/activate")]
    public async Task<IActionResult> ActivateAcademicYear(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(
                new SetAcademicYearActiveCommand(
                    id,
                    true),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }


    [HttpPatch("academic-years/{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateAcademicYear(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(
                new SetAcademicYearActiveCommand(
                    id,
                    false),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }


    [HttpDelete("academic-years/{id:guid}")]
    public async Task<IActionResult> DeleteAcademicYear(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(
                new DeleteAcademicYearCommand(id),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    // =========================================================
// SEMESTERS
// =========================================================

[HttpGet("semesters")]
public async Task<ActionResult<IReadOnlyList<SemesterResponseDto>>> GetSemesters(
    [FromQuery] Guid? academicYearId = null,
    CancellationToken cancellationToken = default)
{
    var result = await _mediator.Send(
        new GetSemestersQuery(academicYearId),
        cancellationToken);

    return Ok(result);
}


[HttpGet("semesters/{id:guid}")]
public async Task<ActionResult<SemesterResponseDto>> GetSemester(
    Guid id,
    CancellationToken cancellationToken)
{
    var semester = await _mediator.Send(
        new GetSemesterByIdQuery(id),
        cancellationToken);

    if (semester is null)
    {
        return NotFound(new
        {
            message = "Semester not found."
        });
    }

    return Ok(semester);
}


[HttpPost("semesters")]
public async Task<ActionResult<SemesterResponseDto>> CreateSemester(
    CreateSemesterCommand command,
    CancellationToken cancellationToken)
{
    try
    {
        var semester = await _mediator.Send(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetSemester),
            new { id = semester.Id },
            semester);
    }
    catch (KeyNotFoundException ex)
    {
        return NotFound(new
        {
            message = ex.Message
        });
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new
        {
            message = ex.Message
        });
    }
}


[HttpPut("semesters/{id:guid}")]
public async Task<ActionResult<SemesterResponseDto>> UpdateSemester(
    Guid id,
    UpdateSemesterCommand command,
    CancellationToken cancellationToken)
{
    if (id != command.Id)
    {
        return BadRequest(new
        {
            message = "The semester ID in the URL does not match the request."
        });
    }

    try
    {
        var semester = await _mediator.Send(
            command,
            cancellationToken);

        if (semester is null)
        {
            return NotFound(new
            {
                message = "Semester not found."
            });
        }

        return Ok(semester);
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new
        {
            message = ex.Message
        });
    }
}


[HttpPatch("semesters/{id:guid}/current")]
public async Task<IActionResult> SetCurrentSemester(
    Guid id,
    CancellationToken cancellationToken)
{
    try
    {
        var result = await _mediator.Send(
            new SetCurrentSemesterCommand(id),
            cancellationToken);

        if (!result)
        {
            return NotFound(new
            {
                message = "Semester not found."
            });
        }

        return Ok(new
        {
            message = "Semester has been set as current."
        });
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new
        {
            message = ex.Message
        });
    }
}


[HttpPatch("semesters/{id:guid}/active")]
public async Task<IActionResult> SetSemesterActive(
    Guid id,
    [FromQuery] bool isActive,
    CancellationToken cancellationToken)
{
    try
    {
        var result = await _mediator.Send(
            new SetSemesterActiveCommand(
                id,
                isActive),
            cancellationToken);

        if (!result)
        {
            return NotFound(new
            {
                message = "Semester not found."
            });
        }

        return Ok(new
        {
            message = isActive
                ? "Semester has been activated."
                : "Semester has been deactivated."
        });
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new
        {
            message = ex.Message
        });
    }
}


[HttpDelete("semesters/{id:guid}")]
public async Task<IActionResult> DeleteSemester(
    Guid id,
    CancellationToken cancellationToken)
{
    try
    {
        var result = await _mediator.Send(
            new DeleteSemesterCommand(id),
            cancellationToken);

        if (!result)
        {
            return NotFound(new
            {
                message = "Semester not found."
            });
        }

        return NoContent();
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new
        {
            message = ex.Message
        });
    }
}
}