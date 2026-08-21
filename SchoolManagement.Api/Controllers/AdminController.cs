using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Api.DTOs.Teachers;
using SchoolManagement.Application.Common.Interfaces;


namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
private readonly SchoolManagementDbContext _context;
private readonly IFileStorageService _fileStorageService;
    public AdminController(IMediator mediator,SchoolManagementDbContext context,IFileStorageService fileStorageService)
    {
        _mediator = mediator;
        _context = context;
        _fileStorageService = fileStorageService;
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


   [HttpPatch("academic-years/{id:guid}/active")]
public async Task<IActionResult> SetAcademicYearActive(
    Guid id,
    [FromQuery] bool isActive,
    CancellationToken cancellationToken)
{
    try
    {
        var result = await _mediator.Send(
            new SetAcademicYearActiveCommand(
                id,
                isActive),
            cancellationToken);

        if (!result)
        {
            return NotFound(new
            {
                message = "Academic year not found."
            });
        }

        return Ok(new
        {
            message = isActive
                ? "Academic year has been activated."
                : "Academic year has been deactivated."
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


 // =========================================================
    // TEACHERS
    // =========================================================

    [HttpGet("teachers")]
    public async Task<ActionResult<IReadOnlyList<TeacherResponseDto>>>
        GetTeachers(
            [FromQuery] bool activeOnly = false,
            CancellationToken cancellationToken = default)
    {
        var query = _context.Teachers
            .AsNoTracking()
            .AsQueryable();

        if (activeOnly)
        {
            query = query.Where(x => x.IsActive);
        }

        var teachers = await query
            .OrderBy(x => x.FullName)
            .Select(x => new TeacherResponseDto
            {
               Id = x.Id,

TeacherCode = x.TeacherCode,

FullName = x.FullName,

Gender = x.Gender,

DateOfBirth = x.DateOfBirth,

PhoneNumber = x.PhoneNumber,

Email = x.Email,

Address = x.Address,

UniversityOrCollege =
    x.UniversityOrCollege,

Department =
    x.Department,

Qualification =
    x.Qualification,

GraduationYear =
    x.GraduationYear,

YearsOfExperience =
    x.YearsOfExperience,

HireDate =
    x.HireDate,

IsActive =
    x.IsActive,

// =====================================================
// DOCUMENTS
// =====================================================

ProfilePhotoUrl =
    x.ProfilePhotoUrl,

EducationDocumentUrl =
    x.EducationDocumentUrl,

ExperienceDocumentUrl =
    x.ExperienceDocumentUrl
            })
            .ToListAsync(cancellationToken);

        return Ok(teachers);
    }


    // =========================================================
    // GET TEACHER
    // =========================================================

    [HttpGet("teachers/{id:guid}")]
    public async Task<ActionResult<TeacherResponseDto>>
        GetTeacher(
            Guid id,
            CancellationToken cancellationToken)
    {
        var teacher = await _context.Teachers
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new TeacherResponseDto
            {
                Id = x.Id,

TeacherCode = x.TeacherCode,

FullName = x.FullName,

Gender = x.Gender,

DateOfBirth = x.DateOfBirth,

PhoneNumber = x.PhoneNumber,

Email = x.Email,

Address = x.Address,

UniversityOrCollege =
    x.UniversityOrCollege,

Department =
    x.Department,

Qualification =
    x.Qualification,

GraduationYear =
    x.GraduationYear,

YearsOfExperience =
    x.YearsOfExperience,

HireDate =
    x.HireDate,

IsActive =
    x.IsActive,

// =====================================================
// DOCUMENTS
// =====================================================

ProfilePhotoUrl =
    x.ProfilePhotoUrl,

EducationDocumentUrl =
    x.EducationDocumentUrl,

ExperienceDocumentUrl =
    x.ExperienceDocumentUrl
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (teacher is null)
        {
            return NotFound(new
            {
                message = "Teacher not found."
            });
        }

        return Ok(teacher);
    }


    // =========================================================
    // CREATE TEACHER
    // =========================================================

  [HttpPost("teachers")]
public async Task<ActionResult<TeacherResponseDto>>
    CreateTeacher(
        [FromForm] CreateTeacherRequest request,
        CancellationToken cancellationToken)
{
    // =====================================================
    // VALIDATION
    // =====================================================

    if (string.IsNullOrWhiteSpace(request.FullName))
    {
        return BadRequest(new
        {
            message = "Full name is required."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Gender))
    {
        return BadRequest(new
        {
            message = "Gender is required."
        });
    }

    if (string.IsNullOrWhiteSpace(request.UniversityOrCollege))
    {
        return BadRequest(new
        {
            message = "University or college is required."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Department))
    {
        return BadRequest(new
        {
            message = "Department is required."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Qualification))
    {
        return BadRequest(new
        {
            message = "Qualification is required."
        });
    }

    if (request.YearsOfExperience < 0)
    {
        return BadRequest(new
        {
            message =
                "Years of experience cannot be negative."
        });
    }


    // =====================================================
    // GENERATE TEACHER CODE
    // =====================================================

    var lastTeacherCode =
        await _context.Teachers
            .OrderByDescending(x => x.TeacherCode)
            .Select(x => x.TeacherCode)
            .FirstOrDefaultAsync(
                cancellationToken);

    var nextNumber = 1;

    if (!string.IsNullOrWhiteSpace(lastTeacherCode))
    {
        var numberPart =
            lastTeacherCode.Replace("TCH-", "");

        if (int.TryParse(
            numberPart,
            out var lastNumber))
        {
            nextNumber =
                lastNumber + 1;
        }
    }

    var teacherCode =
        $"TCH-{nextNumber:D4}";


    // =====================================================
    // FILE UPLOADS
    // =====================================================

    string? profilePhotoUrl = null;

    string? educationDocumentUrl = null;

    string? experienceDocumentUrl = null;


    if (request.ProfilePhoto is not null)
    {
        profilePhotoUrl =
            await _fileStorageService.SaveAsync(
                request.ProfilePhoto,
                "teachers/profile",
                cancellationToken);
    }


    if (request.EducationDocument is not null)
    {
        educationDocumentUrl =
            await _fileStorageService.SaveAsync(
                request.EducationDocument,
                "teachers/education",
                cancellationToken);
    }


    if (request.ExperienceDocument is not null)
    {
        experienceDocumentUrl =
            await _fileStorageService.SaveAsync(
                request.ExperienceDocument,
                "teachers/experience",
                cancellationToken);
    }


    // =====================================================
    // CREATE TEACHER
    // =====================================================

    var teacher = new Teacher
    {
        Id = Guid.NewGuid(),

        TeacherCode =
            teacherCode,

        FullName =
            request.FullName.Trim(),

        Gender =
            request.Gender.Trim(),

        DateOfBirth =
            request.DateOfBirth,

        PhoneNumber =
            request.PhoneNumber?.Trim(),

        Email =
            request.Email?.Trim(),

        Address =
            request.Address?.Trim(),

        UniversityOrCollege =
            request.UniversityOrCollege.Trim(),

        Department =
            request.Department.Trim(),

        Qualification =
            request.Qualification.Trim(),

        GraduationYear =
            request.GraduationYear,

        YearsOfExperience =
            request.YearsOfExperience,

        HireDate =
            request.HireDate,

        ProfilePhotoUrl =
            profilePhotoUrl,

        EducationDocumentUrl =
            educationDocumentUrl,

        ExperienceDocumentUrl =
            experienceDocumentUrl,

        IsActive = true
    };


    // =====================================================
    // SAVE
    // =====================================================

    _context.Teachers.Add(teacher);

    await _context.SaveChangesAsync(
        cancellationToken);


    // =====================================================
    // RESPONSE
    // =====================================================

    return CreatedAtAction(
        nameof(GetTeacher),
        new
        {
            id = teacher.Id
        },
        ToTeacherResponse(teacher));
}


    // =========================================================
    // UPDATE TEACHER
    // =========================================================

  [HttpPut("teachers/{id:guid}")]
public async Task<ActionResult<TeacherResponseDto>>
    UpdateTeacher(
        Guid id,
        [FromForm] UpdateTeacherRequest request,
        CancellationToken cancellationToken)
{
    // =====================================================
    // FIND TEACHER
    // =====================================================

    var teacher =
        await _context.Teachers
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

    if (teacher is null)
    {
        return NotFound(new
        {
            message = "Teacher not found."
        });
    }


    // =====================================================
    // VALIDATION
    // =====================================================

    if (string.IsNullOrWhiteSpace(
            request.FullName))
    {
        return BadRequest(new
        {
            message = "Full name is required."
        });
    }

    if (string.IsNullOrWhiteSpace(
            request.Gender))
    {
        return BadRequest(new
        {
            message = "Gender is required."
        });
    }

    if (string.IsNullOrWhiteSpace(
            request.UniversityOrCollege))
    {
        return BadRequest(new
        {
            message =
                "University or college is required."
        });
    }

    if (string.IsNullOrWhiteSpace(
            request.Department))
    {
        return BadRequest(new
        {
            message = "Department is required."
        });
    }

    if (string.IsNullOrWhiteSpace(
            request.Qualification))
    {
        return BadRequest(new
        {
            message = "Qualification is required."
        });
    }

    if (request.YearsOfExperience < 0)
    {
        return BadRequest(new
        {
            message =
                "Years of experience cannot be negative."
        });
    }


    // =====================================================
    // UPDATE PERSONAL INFORMATION
    // =====================================================

    // TeacherCode is intentionally NOT changed.

    teacher.FullName =
        request.FullName.Trim();

    teacher.Gender =
        request.Gender.Trim();

    teacher.DateOfBirth =
        request.DateOfBirth;

    teacher.PhoneNumber =
        request.PhoneNumber?.Trim();

    teacher.Email =
        request.Email?.Trim();

    teacher.Address =
        request.Address?.Trim();


    // =====================================================
    // UPDATE EDUCATION
    // =====================================================

    teacher.UniversityOrCollege =
        request.UniversityOrCollege.Trim();

    teacher.Department =
        request.Department.Trim();

    teacher.Qualification =
        request.Qualification.Trim();

    teacher.GraduationYear =
        request.GraduationYear;


    // =====================================================
    // UPDATE PROFESSIONAL INFORMATION
    // =====================================================

    teacher.YearsOfExperience =
        request.YearsOfExperience;

    teacher.HireDate =
        request.HireDate;


    // =====================================================
    // PROFILE PHOTO
    // =====================================================

    if (request.ProfilePhoto is not null)
    {
        if (!string.IsNullOrWhiteSpace(
                teacher.ProfilePhotoUrl))
        {
            await _fileStorageService.DeleteAsync(
                teacher.ProfilePhotoUrl,
                cancellationToken);
        }

        teacher.ProfilePhotoUrl =
            await _fileStorageService.SaveAsync(
                request.ProfilePhoto,
                "teachers/profile",
                cancellationToken);
    }


    // =====================================================
    // EDUCATION DOCUMENT
    // =====================================================

    if (request.EducationDocument is not null)
    {
        if (!string.IsNullOrWhiteSpace(
                teacher.EducationDocumentUrl))
        {
            await _fileStorageService.DeleteAsync(
                teacher.EducationDocumentUrl,
                cancellationToken);
        }

        teacher.EducationDocumentUrl =
            await _fileStorageService.SaveAsync(
                request.EducationDocument,
                "teachers/education",
                cancellationToken);
    }


    // =====================================================
    // EXPERIENCE DOCUMENT
    // =====================================================

    if (request.ExperienceDocument is not null)
    {
        if (!string.IsNullOrWhiteSpace(
                teacher.ExperienceDocumentUrl))
        {
            await _fileStorageService.DeleteAsync(
                teacher.ExperienceDocumentUrl,
                cancellationToken);
        }

        teacher.ExperienceDocumentUrl =
            await _fileStorageService.SaveAsync(
                request.ExperienceDocument,
                "teachers/experience",
                cancellationToken);
    }


    // =====================================================
    // SAVE
    // =====================================================

    await _context.SaveChangesAsync(
        cancellationToken);


    // =====================================================
    // RESPONSE
    // =====================================================

    return Ok(
        ToTeacherResponse(teacher));
}
    // =========================================================
    // ACTIVATE / DEACTIVATE
    // =========================================================

    [HttpPatch("teachers/{id:guid}/active")]
    public async Task<IActionResult>
        SetTeacherActive(
            Guid id,
            [FromQuery] bool isActive,
            CancellationToken cancellationToken)
    {
        var teacher =
            await _context.Teachers
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

        if (teacher is null)
        {
            return NotFound(new
            {
                message = "Teacher not found."
            });
        }

        teacher.IsActive = isActive;

        await _context.SaveChangesAsync(
            cancellationToken);

        return Ok(new
        {
            message = isActive
                ? "Teacher activated successfully."
                : "Teacher deactivated successfully."
        });
    }


    // =========================================================
    // DELETE
    // =========================================================

    [HttpDelete("teachers/{id:guid}")]
    public async Task<IActionResult>
        DeleteTeacher(
            Guid id,
            CancellationToken cancellationToken)
    {
        var teacher =
            await _context.Teachers
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

        if (teacher is null)
        {
            return NotFound(new
            {
                message = "Teacher not found."
            });
        }

        var hasAssignments =
            await _context.SubjectAssignments
                .AnyAsync(
                    x => x.TeacherId == id,
                    cancellationToken);

        var isHomeroomTeacher =
            await _context.ClassSections
                .AnyAsync(
                    x => x.HomeroomTeacherId == id,
                    cancellationToken);

        if (hasAssignments ||
            isHomeroomTeacher)
        {
            return Conflict(new
            {
                message =
                    "This teacher cannot be deleted because they are assigned to a subject or class section."
            });
        }

        _context.Teachers.Remove(teacher);

        await _context.SaveChangesAsync(
            cancellationToken);

        return NoContent();
    }


    // =========================================================
    // MAPPING
    // =========================================================

    private static TeacherResponseDto
        ToTeacherResponse(Teacher teacher)
    {
        return new TeacherResponseDto
        {
            Id = teacher.Id,
            TeacherCode = teacher.TeacherCode,
            FullName = teacher.FullName,
            Gender = teacher.Gender,
            DateOfBirth = teacher.DateOfBirth,
            PhoneNumber = teacher.PhoneNumber,
            Email = teacher.Email,
            Address = teacher.Address,
            UniversityOrCollege =
                teacher.UniversityOrCollege,
            Department =
                teacher.Department,
            Qualification =
                teacher.Qualification,
            GraduationYear =
                teacher.GraduationYear,
            YearsOfExperience =
                teacher.YearsOfExperience,
            HireDate =
                teacher.HireDate,
            IsActive =
                teacher.IsActive
        };
    }

}