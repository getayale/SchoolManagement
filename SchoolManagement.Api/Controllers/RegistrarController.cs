using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities.Enums;
using SchoolManagement.Domain.Enums;


using SchoolManagement.Application.Grades.Commands;
using SchoolManagement.Application.Grades.DTOs;
using SchoolManagement.Application.Grades.Queries;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Application.Registrar.DTOs;
namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/registrar")]
[Authorize(Roles = "Registrar")]
public class RegistrarController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly SchoolManagementDbContext _context;

    public RegistrarController(IMediator mediator,SchoolManagementDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }


    // =========================================================
    // GRADES
    // =========================================================

    [HttpGet("grades")]
    public async Task<
        ActionResult<IReadOnlyList<GradeResponseDto>>>
        GetGrades(
            [FromQuery] bool activeOnly = false,
            CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetGradesQuery(activeOnly),
            cancellationToken);

        return Ok(result);
    }


    // ---------------------------------------------------------
    // GET GRADE BY ID
    // ---------------------------------------------------------

    [HttpGet("grades/{id:guid}")]
    public async Task<ActionResult<GradeResponseDto>>
        GetGrade(
            Guid id,
            CancellationToken cancellationToken)
    {
        var grade = await _mediator.Send(
            new GetGradeByIdQuery(id),
            cancellationToken);

        if (grade is null)
        {
            return NotFound(new
            {
                message = "Grade not found."
            });
        }

        return Ok(grade);
    }


    // ---------------------------------------------------------
    // CREATE GRADE
    // ---------------------------------------------------------

    [HttpPost("grades")]
    public async Task<ActionResult<GradeResponseDto>>
        CreateGrade(
            CreateGradeCommand command,
            CancellationToken cancellationToken)
    {
        try
        {
            var grade = await _mediator.Send(
                command,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetGrade),
                new { id = grade.Id },
                grade);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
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


    // ---------------------------------------------------------
    // UPDATE GRADE
    // ---------------------------------------------------------

    [HttpPut("grades/{id:guid}")]
    public async Task<ActionResult<GradeResponseDto>>
        UpdateGrade(
            Guid id,
            UpdateGradeCommand command,
            CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new
            {
                message =
                    "The grade ID in the URL does not match the request."
            });
        }

        try
        {
            var grade = await _mediator.Send(
                command,
                cancellationToken);

            if (grade is null)
            {
                return NotFound(new
                {
                    message = "Grade not found."
                });
            }

            return Ok(grade);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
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


    // ---------------------------------------------------------
    // ACTIVATE / DEACTIVATE GRADE
    // ---------------------------------------------------------

    [HttpPatch("grades/{id:guid}/active")]
    public async Task<IActionResult>
        SetGradeActive(
            Guid id,
            [FromQuery] bool isActive,
            CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(
                new SetGradeActiveCommand(
                    id,
                    isActive),
                cancellationToken);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Grade not found."
                });
            }

            return Ok(new
            {
                message = isActive
                    ? "Grade activated successfully."
                    : "Grade deactivated successfully."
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


    // ---------------------------------------------------------
    // DELETE GRADE
    // ---------------------------------------------------------

    [HttpDelete("grades/{id:guid}")]
    public async Task<IActionResult>
        DeleteGrade(
            Guid id,
            CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(
                new DeleteGradeCommand(id),
                cancellationToken);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Grade not found."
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
// REGISTRAR DASHBOARD
// =========================================================

[HttpGet("dashboard")]
public async Task<ActionResult<RegistrarDashboardDto>>
    GetDashboard(
        CancellationToken cancellationToken)
{
    // =====================================================
    // STATISTICS
    // =====================================================

    var totalStudents =
        await _context.Students
            .CountAsync(cancellationToken);

    var totalEnrollments =
        await _context.Enrollments
            .CountAsync(cancellationToken);

    var totalTeachers =
        await _context.Teachers
            .CountAsync(cancellationToken);

    var totalSections =
        await _context.ClassSections
            .CountAsync(cancellationToken);

    var totalSubjects =
        await _context.Subjects
            .CountAsync(cancellationToken);

    var pendingRegistrations =
        await _context.Enrollments
            .CountAsync(
                x => !x.IsActive,
                cancellationToken);


    // =====================================================
    // CURRENT ACADEMIC YEAR
    // =====================================================

    var currentAcademicYear =
        await _context.AcademicYears
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.IsCurrent,
                cancellationToken);


    // =====================================================
    // CURRENT SEMESTER
    // =====================================================

    var currentSemester =
        currentAcademicYear == null
            ? null
            : await _context.Semesters
                .AsNoTracking()
                .Where(x =>
                    x.AcademicYearId ==
                    currentAcademicYear.Id)
                .FirstOrDefaultAsync(
                    x => x.IsCurrent,
                    cancellationToken);


    // =====================================================
    // GRADE OVERVIEW
    // =====================================================

    var academicOverview =
        await _context.Grades
            .AsNoTracking()
            .OrderBy(x => x.Level)
            .Select(x => new RegistrarGradeOverviewDto
            {
                GradeId = x.Id,

                Grade = x.Name,

                Sections =
                    x.ClassSections
                        .Count(s => s.IsActive),

                Students =
                    x.ClassSections
                        .SelectMany(s => s.Enrollments)
                        .Count()
            })
            .ToListAsync(cancellationToken);


    // =====================================================
    // UPCOMING EVENTS
    // =====================================================

    var today =
        DateTime.UtcNow.Date;

    var upcomingEvents =
        await _context.SchoolEvents
            .AsNoTracking()
            .Where(x =>
                x.StartDate >= today)
            .OrderBy(x => x.StartDate)
            .Take(5)
            .Select(x => new RegistrarUpcomingEventDto
            {
                Id = x.Id,

                Title = x.Title,

                Date = x.StartDate,

                Type = "event"
            })
            .ToListAsync(cancellationToken);


    // =====================================================
    // RESPONSE
    // =====================================================

    var result =
        new RegistrarDashboardDto
        {
            TotalStudents =
                totalStudents,

            TotalEnrollments =
                totalEnrollments,

            TotalTeachers =
                totalTeachers,

            TotalSections =
                totalSections,

            TotalSubjects =
                totalSubjects,

            PendingRegistrations =
                pendingRegistrations,

            CurrentAcademicYear =
                currentAcademicYear?.Name,

            CurrentSemester =
                currentSemester == null
                    ? null
                    : GetSemesterName(
                        currentSemester.Type),

            AcademicOverview =
                academicOverview,

            UpcomingEvents =
                upcomingEvents
        };

    return Ok(result);
}


// =========================================================
// SEMESTER NAME
// =========================================================

private static string GetSemesterName(
    SemesterType type)
{
    return type switch
    {
       SemesterType.MidSemester => "Mid Semester",
        SemesterType.FirstSemester => "First Semester", 
        SemesterType.QuarterSemester => "Quarter Semester", 
        SemesterType.SecondSemester => "Second Semester",
         _ => "Unknown Semester"
    };
}

// =========================================================
// CLASS SECTIONS
// =========================================================

// GET ALL SECTIONS
// GET /api/registrar/sections
// Optional:
// ?gradeId=...
// ?academicYearId=...
// ?activeOnly=true
[HttpGet("sections")]
public async Task<IActionResult> GetSections(
    [FromQuery] Guid? gradeId = null,
    [FromQuery] Guid? academicYearId = null,
    [FromQuery] bool activeOnly = false,
    CancellationToken cancellationToken = default)
{
    var query = _context.ClassSections
        .AsNoTracking()
        .Include(x => x.Grade)
        .Include(x => x.AcademicYear)
        .Include(x => x.HomeroomTeacher)
        .AsQueryable();

    if (gradeId.HasValue)
    {
        query = query.Where(
            x => x.GradeId == gradeId.Value);
    }

    if (academicYearId.HasValue)
    {
        query = query.Where(
            x => x.AcademicYearId == academicYearId.Value);
    }

    if (activeOnly)
    {
        query = query.Where(
            x => x.IsActive);
    }

    var sections = await query
        .OrderBy(x => x.Grade.Level)
        .ThenBy(x => x.SectionName)
        .Select(x => new
        {
            x.Id,

            x.SectionName,

            x.Capacity,

            x.IsActive,

            GradeId = x.GradeId,

            Grade = x.Grade.Name,

            AcademicYearId = x.AcademicYearId,

            AcademicYear = x.AcademicYear.Name,

            HomeroomTeacherId = x.HomeroomTeacherId,

            HomeroomTeacher =
                x.HomeroomTeacher == null
                    ? null
                    : x.HomeroomTeacher.FullName,

            StudentCount =
                x.Enrollments.Count()
        })
        .ToListAsync(cancellationToken);

    return Ok(sections);
}


// =========================================================
// GET SECTION BY ID
// =========================================================

[HttpGet("sections/{id:guid}")]
public async Task<IActionResult> GetSection(
    Guid id,
    CancellationToken cancellationToken)
{
    var section = await _context.ClassSections
        .AsNoTracking()
        .Include(x => x.Grade)
        .Include(x => x.AcademicYear)
        .Include(x => x.HomeroomTeacher)
        .Where(x => x.Id == id)
        .Select(x => new
        {
            x.Id,

            x.SectionName,

            x.Capacity,

            x.IsActive,

            GradeId = x.GradeId,

            Grade = x.Grade.Name,

            AcademicYearId = x.AcademicYearId,

            AcademicYear = x.AcademicYear.Name,

            HomeroomTeacherId = x.HomeroomTeacherId,

            HomeroomTeacher =
                x.HomeroomTeacher == null
                    ? null
                    : x.HomeroomTeacher.FullName,

            StudentCount =
                x.Enrollments.Count()
        })
        .FirstOrDefaultAsync(cancellationToken);

    if (section is null)
    {
        return NotFound(new
        {
            message = "Class section not found."
        });
    }

    return Ok(section);
}


// =========================================================
// CREATE SECTION
// =========================================================

[HttpPost("sections")]
public async Task<IActionResult> CreateSection(
    [FromBody] CreateSectionRequest request,
    CancellationToken cancellationToken)
{
    if (string.IsNullOrWhiteSpace(request.SectionName))
    {
        return BadRequest(new
        {
            message = "Section name is required."
        });
    }

    if (request.Capacity <= 0)
    {
        return BadRequest(new
        {
            message = "Section capacity must be greater than zero."
        });
    }


    // -----------------------------------------------------
    // CHECK GRADE
    // -----------------------------------------------------

    var grade = await _context.Grades
        .FirstOrDefaultAsync(
            x => x.Id == request.GradeId,
            cancellationToken);

    if (grade is null)
    {
        return BadRequest(new
        {
            message = "Grade not found."
        });
    }

    if (!grade.IsActive)
    {
        return BadRequest(new
        {
            message = "An inactive grade cannot have a new section."
        });
    }


    // -----------------------------------------------------
    // CHECK ACADEMIC YEAR
    // -----------------------------------------------------

    var academicYear = await _context.AcademicYears
        .FirstOrDefaultAsync(
            x => x.Id == request.AcademicYearId,
            cancellationToken);

    if (academicYear is null)
    {
        return BadRequest(new
        {
            message = "Academic year not found."
        });
    }

    if (!academicYear.IsActive)
    {
        return BadRequest(new
        {
            message =
                "An inactive academic year cannot have a new section."
        });
    }


    // -----------------------------------------------------
    // CHECK DUPLICATE SECTION
    // -----------------------------------------------------

    var sectionName = request.SectionName.Trim();

    var duplicate = await _context.ClassSections
        .AnyAsync(
            x =>
                x.GradeId == request.GradeId &&
                x.AcademicYearId == request.AcademicYearId &&
                x.SectionName == sectionName,
            cancellationToken);

    if (duplicate)
    {
        return Conflict(new
        {
            message =
                $"Section '{sectionName}' already exists for this grade and academic year."
        });
    }


    // -----------------------------------------------------
    // CHECK HOMEROOM TEACHER
    // -----------------------------------------------------

    if (request.HomeroomTeacherId.HasValue)
    {
        var teacherExists = await _context.Teachers
            .AnyAsync(
                x =>
                    x.Id ==
                    request.HomeroomTeacherId.Value,
                cancellationToken);

        if (!teacherExists)
        {
            return BadRequest(new
            {
                message = "Homeroom teacher not found."
            });
        }
    }


    // -----------------------------------------------------
    // CREATE
    // -----------------------------------------------------

    var section = new SchoolManagement.Domain.Entities.ClassSection
    {
        Id = Guid.NewGuid(),

        SectionName = sectionName,

        Capacity = request.Capacity,

        GradeId = request.GradeId,

        AcademicYearId =
            request.AcademicYearId,

        HomeroomTeacherId =
            request.HomeroomTeacherId,

        IsActive = true
    };

    _context.ClassSections.Add(section);

    await _context.SaveChangesAsync(
        cancellationToken);


    // -----------------------------------------------------
    // RETURN CREATED SECTION
    // -----------------------------------------------------

    return CreatedAtAction(
        nameof(GetSection),
        new
        {
            id = section.Id
        },
        new
        {
            section.Id,

            section.SectionName,

            section.Capacity,

            section.IsActive,

            section.GradeId,

            Grade = grade.Name,

            section.AcademicYearId,

            AcademicYear = academicYear.Name,

            section.HomeroomTeacherId,

            StudentCount = 0
        });
}


// =========================================================
// UPDATE SECTION
// =========================================================

[HttpPut("sections/{id:guid}")]
public async Task<IActionResult> UpdateSection(
    Guid id,
    [FromBody] UpdateSectionRequest request,
    CancellationToken cancellationToken)
{
    if (string.IsNullOrWhiteSpace(request.SectionName))
    {
        return BadRequest(new
        {
            message = "Section name is required."
        });
    }

    if (request.Capacity <= 0)
    {
        return BadRequest(new
        {
            message = "Section capacity must be greater than zero."
        });
    }


    var section = await _context.ClassSections
        .FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

    if (section is null)
    {
        return NotFound(new
        {
            message = "Class section not found."
        });
    }


    // -----------------------------------------------------
    // CHECK GRADE
    // -----------------------------------------------------

    var gradeExists = await _context.Grades
        .AnyAsync(
            x =>
                x.Id == request.GradeId &&
                x.IsActive,
            cancellationToken);

    if (!gradeExists)
    {
        return BadRequest(new
        {
            message = "Active grade not found."
        });
    }


    // -----------------------------------------------------
    // CHECK ACADEMIC YEAR
    // -----------------------------------------------------

    var academicYearExists =
        await _context.AcademicYears
            .AnyAsync(
                x =>
                    x.Id ==
                    request.AcademicYearId &&
                    x.IsActive,
                cancellationToken);

    if (!academicYearExists)
    {
        return BadRequest(new
        {
            message =
                "Active academic year not found."
        });
    }


    var sectionName =
        request.SectionName.Trim();


    // -----------------------------------------------------
    // CHECK DUPLICATE
    // -----------------------------------------------------

    var duplicate =
        await _context.ClassSections
            .AnyAsync(
                x =>
                    x.Id != id &&
                    x.GradeId ==
                        request.GradeId &&
                    x.AcademicYearId ==
                        request.AcademicYearId &&
                    x.SectionName ==
                        sectionName,
                cancellationToken);

    if (duplicate)
    {
        return Conflict(new
        {
            message =
                $"Section '{sectionName}' already exists for this grade and academic year."
        });
    }


    // -----------------------------------------------------
    // CHECK TEACHER
    // -----------------------------------------------------

    if (request.HomeroomTeacherId.HasValue)
    {
        var teacherExists =
            await _context.Teachers
                .AnyAsync(
                    x =>
                        x.Id ==
                        request.HomeroomTeacherId.Value,
                    cancellationToken);

        if (!teacherExists)
        {
            return BadRequest(new
            {
                message =
                    "Homeroom teacher not found."
            });
        }
    }


    // -----------------------------------------------------
    // UPDATE
    // -----------------------------------------------------

    section.SectionName =
        sectionName;

    section.Capacity =
        request.Capacity;

    section.GradeId =
        request.GradeId;

    section.AcademicYearId =
        request.AcademicYearId;

    section.HomeroomTeacherId =
        request.HomeroomTeacherId;


    await _context.SaveChangesAsync(
        cancellationToken);

    return Ok(new
    {
        message =
            "Class section updated successfully.",

        section.Id,

        section.SectionName,

        section.Capacity,

        section.IsActive,

        section.GradeId,

        section.AcademicYearId,

        section.HomeroomTeacherId
    });
}


// =========================================================
// ACTIVATE / DEACTIVATE SECTION
// =========================================================

[HttpPatch("sections/{id:guid}/active")]
public async Task<IActionResult> SetSectionActive(
    Guid id,
    [FromQuery] bool isActive,
    CancellationToken cancellationToken)
{
    var section = await _context.ClassSections
        .FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

    if (section is null)
    {
        return NotFound(new
        {
            message = "Class section not found."
        });
    }


    // -----------------------------------------------------
    // DEACTIVATION PROTECTION
    // -----------------------------------------------------

    if (!isActive)
    {
        var hasStudents =
            await _context.Enrollments
                .AnyAsync(
                    x =>
                        x.ClassSectionId == id &&
                        x.IsActive,
                    cancellationToken);

        if (hasStudents)
        {
            return Conflict(new
            {
                message =
                    "This section cannot be deactivated because it has active student enrollments."
            });
        }
    }


    section.IsActive = isActive;

    await _context.SaveChangesAsync(
        cancellationToken);

    return Ok(new
    {
        message = isActive
            ? "Class section activated successfully."
            : "Class section deactivated successfully."
    });
}


// =========================================================
// DELETE SECTION
// =========================================================

[HttpDelete("sections/{id:guid}")]
public async Task<IActionResult> DeleteSection(
    Guid id,
    CancellationToken cancellationToken)
{
    var section = await _context.ClassSections
        .FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

    if (section is null)
    {
        return NotFound(new
        {
            message = "Class section not found."
        });
    }


    // -----------------------------------------------------
    // PROTECT STUDENT HISTORY
    // -----------------------------------------------------

    var hasEnrollments =
        await _context.Enrollments
            .AnyAsync(
                x =>
                    x.ClassSectionId == id,
                cancellationToken);

    if (hasEnrollments)
    {
        return Conflict(new
        {
            message =
                "This section cannot be deleted because it contains student enrollment records."
        });
    }


    // -----------------------------------------------------
    // PROTECT SUBJECT ASSIGNMENTS
    // -----------------------------------------------------

    var hasSubjectAssignments =
        await _context.SubjectAssignments
            .AnyAsync(
                x =>
                    x.ClassSectionId == id,
                cancellationToken);

    if (hasSubjectAssignments)
    {
        return Conflict(new
        {
            message =
                "This section cannot be deleted because it contains subject assignments."
        });
    }


    _context.ClassSections.Remove(section);

    await _context.SaveChangesAsync(
        cancellationToken);

    return NoContent();
}

// =========================================================
// ACADEMIC YEARS
// =========================================================

[HttpGet("academic-years")]
public async Task<IActionResult> GetAcademicYears(
    [FromQuery] bool activeOnly = false,
    CancellationToken cancellationToken = default)
{
    var query = _context.AcademicYears
        .AsNoTracking()
        .AsQueryable();

    if (activeOnly)
    {
        query = query.Where(x => x.IsActive);
    }

    var academicYears = await query
        .OrderByDescending(x => x.IsCurrent)
        .ThenByDescending(x => x.Name)
        .Select(x => new
        {
            x.Id,
            x.Name,
            x.IsActive,
            x.IsCurrent
        })
        .ToListAsync(cancellationToken);

    return Ok(academicYears);
}

// =========================================================
// TEACHERS
// =========================================================

// GET /api/registrar/teachers
// Optional:
// ?activeOnly=true
[HttpGet("teachers")]
public async Task<IActionResult> GetTeachers(
    [FromQuery] bool activeOnly = true,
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
        .Select(x => new
        {
            x.Id,
            x.FullName,
            x.IsActive
        })
        .ToListAsync(cancellationToken);

    return Ok(teachers);
}
public class CreateSectionRequest
{
    public string SectionName { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public Guid GradeId { get; set; }

    public Guid AcademicYearId { get; set; }

    public Guid? HomeroomTeacherId { get; set; }
}

public class UpdateSectionRequest
{
    public string SectionName { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public Guid GradeId { get; set; }

    public Guid AcademicYearId { get; set; }

    public Guid? HomeroomTeacherId { get; set; }
}
}