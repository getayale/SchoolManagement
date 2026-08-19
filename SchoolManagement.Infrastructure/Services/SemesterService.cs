using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Semesters.Commands;
using SchoolManagement.Application.Semesters.DTOs;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class SemesterService : ISemesterService
{
    private readonly SchoolManagementDbContext _context;

    public SemesterService(
        SchoolManagementDbContext context)
    {
        _context = context;
    }


    // =========================================================
    // CREATE
    // =========================================================

    public async Task<SemesterResponseDto> CreateAsync(
        CreateSemesterCommand request,
        CancellationToken cancellationToken = default)
    {
        // -----------------------------------------------------
        // Check Academic Year
        // -----------------------------------------------------

        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(
                x => x.Id == request.AcademicYearId,
                cancellationToken);

        if (academicYear is null)
        {
            throw new KeyNotFoundException(
                "Academic year not found.");
        }

        if (!academicYear.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot create a semester for an inactive academic year.");
        }


        // -----------------------------------------------------
        // Validate Semester Type
        // -----------------------------------------------------

        ValidateSemesterType(request.Type);


        // -----------------------------------------------------
        // Prevent Duplicate Semester Type
        // -----------------------------------------------------

        var exists = await _context.Semesters
            .AnyAsync(
                x =>
                    x.AcademicYearId ==
                        request.AcademicYearId &&
                    x.Type == request.Type,
                cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException(
                $"The {GetSemesterName(request.Type)} already exists for academic year '{academicYear.Name}'.");
        }


        // -----------------------------------------------------
        // Maximum Mark
        // -----------------------------------------------------

        var maximumMark =
            GetMaximumMark(request.Type);


        // -----------------------------------------------------
        // Create
        // -----------------------------------------------------

        var semester = new Semester
        {
            Id = Guid.NewGuid(),

            Type = request.Type,

            MaximumMark = maximumMark,

            AcademicYearId =
                request.AcademicYearId,

            IsCurrent = false,

            IsActive = true
        };

        _context.Semesters.Add(semester);

        await _context.SaveChangesAsync(
            cancellationToken);

        return MapToDto(
            semester,
            academicYear.Name);
    }


    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<
        IReadOnlyList<SemesterResponseDto>>
        GetAllAsync(
            Guid? academicYearId = null,
            CancellationToken cancellationToken = default)
    {
        var query = _context.Semesters
            .AsNoTracking()
            .Include(x => x.AcademicYear)
            .AsQueryable();


        // -----------------------------------------------------
        // Filter by Academic Year
        // -----------------------------------------------------

        if (academicYearId.HasValue)
        {
            query = query.Where(
                x =>
                    x.AcademicYearId ==
                    academicYearId.Value);
        }


        // -----------------------------------------------------
        // Order
        // -----------------------------------------------------

        var semesters = await query
            .OrderBy(x => x.AcademicYear.StartDate)
            .ThenBy(x => x.Type)
            .ToListAsync(cancellationToken);


        return semesters
            .Select(x =>
                MapToDto(
                    x,
                    x.AcademicYear.Name))
            .ToList();
    }


    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<SemesterResponseDto?>
        GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
    {
        var semester = await _context.Semesters
            .AsNoTracking()
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (semester is null)
        {
            return null;
        }

        return MapToDto(
            semester,
            semester.AcademicYear.Name);
    }


    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<SemesterResponseDto?>
        UpdateAsync(
            Guid id,
            UpdateSemesterCommand request,
            CancellationToken cancellationToken = default)
    {
        var semester = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (semester is null)
        {
            return null;
        }


        // -----------------------------------------------------
        // Validate Semester Type
        // -----------------------------------------------------

        ValidateSemesterType(request.Type);


        // -----------------------------------------------------
        // Prevent changing to duplicate type
        // -----------------------------------------------------

        var duplicate = await _context.Semesters
            .AnyAsync(
                x =>
                    x.Id != id &&
                    x.AcademicYearId ==
                        semester.AcademicYearId &&
                    x.Type == request.Type,
                cancellationToken);

        if (duplicate)
        {
            throw new InvalidOperationException(
                $"The {GetSemesterName(request.Type)} already exists for this academic year.");
        }


        // -----------------------------------------------------
        // Update Type
        // -----------------------------------------------------

        semester.Type = request.Type;

        // Maximum mark is always controlled by the system.
        semester.MaximumMark =
            GetMaximumMark(request.Type);


        await _context.SaveChangesAsync(
            cancellationToken);


        return MapToDto(
            semester,
            semester.AcademicYear.Name);
    }


    // =========================================================
    // SET CURRENT
    // =========================================================

    public async Task<bool> SetCurrentAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var semester = await _context.Semesters
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (semester is null)
        {
            return false;
        }


        // -----------------------------------------------------
        // Cannot set inactive semester as current
        // -----------------------------------------------------

        if (!semester.IsActive)
        {
            throw new InvalidOperationException(
                "An inactive semester cannot be set as current.");
        }


        // -----------------------------------------------------
        // Check Academic Year
        // -----------------------------------------------------

        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(
                x =>
                    x.Id ==
                    semester.AcademicYearId,
                cancellationToken);

        if (academicYear is null)
        {
            throw new KeyNotFoundException(
                "Academic year not found.");
        }


        if (!academicYear.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot set a semester as current for an inactive academic year.");
        }


        // -----------------------------------------------------
        // Remove current from other semesters
        // in the SAME academic year
        // -----------------------------------------------------

        var currentSemesters =
            await _context.Semesters
                .Where(
                    x =>
                        x.AcademicYearId ==
                            semester.AcademicYearId &&
                        x.IsCurrent &&
                        x.Id != semester.Id)
                .ToListAsync(cancellationToken);


        foreach (var currentSemester
                 in currentSemesters)
        {
            currentSemester.IsCurrent = false;
        }


        // -----------------------------------------------------
        // Set new current semester
        // -----------------------------------------------------

        semester.IsCurrent = true;


        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }


    // =========================================================
    // ACTIVATE / DEACTIVATE
    // =========================================================

    public async Task<bool> SetActiveAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var semester = await _context.Semesters
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (semester is null)
        {
            return false;
        }


        // -----------------------------------------------------
        // Do not deactivate current semester
        // -----------------------------------------------------

        if (!isActive &&
            semester.IsCurrent)
        {
            throw new InvalidOperationException(
                "The current semester cannot be deactivated.");
        }


        semester.IsActive = isActive;


        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }


    // =========================================================
    // DELETE
    // =========================================================

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var semester = await _context.Semesters
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (semester is null)
        {
            return false;
        }


        // -----------------------------------------------------
        // Current semester cannot be deleted
        // -----------------------------------------------------

        if (semester.IsCurrent)
        {
            throw new InvalidOperationException(
                "The current semester cannot be deleted.");
        }


        // -----------------------------------------------------
        // Assessments
        // -----------------------------------------------------

        var hasAssessments =
            await _context.Assessments
                .AnyAsync(
                    x => x.SemesterId == id,
                    cancellationToken);

        if (hasAssessments)
        {
            throw new InvalidOperationException(
                "This semester cannot be deleted because it contains assessments.");
        }


        // -----------------------------------------------------
        // Report Cards
        // -----------------------------------------------------

        var hasReportCards =
            await _context.ReportCards
                .AnyAsync(
                    x => x.SemesterId == id,
                    cancellationToken);

        if (hasReportCards)
        {
            throw new InvalidOperationException(
                "This semester cannot be deleted because it contains report cards.");
        }


        // -----------------------------------------------------
        // School Fees
        // -----------------------------------------------------

        var hasSchoolFees =
            await _context.SchoolFees
                .AnyAsync(
                    x => x.SemesterId == id,
                    cancellationToken);

        if (hasSchoolFees)
        {
            throw new InvalidOperationException(
                "This semester cannot be deleted because it contains school fee records.");
        }


        // -----------------------------------------------------
        // Delete
        // -----------------------------------------------------

        _context.Semesters.Remove(
            semester);

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }


    // =========================================================
    // VALIDATE SEMESTER TYPE
    // =========================================================

    private static void ValidateSemesterType(
        SemesterType type)
    {
        if (!Enum.IsDefined(
                typeof(SemesterType),
                type))
        {
            throw new ArgumentException(
                "Invalid semester type.");
        }
    }


    // =========================================================
    // GET MAXIMUM MARK
    // =========================================================

    private static decimal GetMaximumMark(
        SemesterType type)
    {
        return type switch
        {
            SemesterType.MidSemester =>
                50m,

            SemesterType.FirstSemester =>
                100m,

            SemesterType.QuarterSemester =>
                50m,

            SemesterType.SecondSemester =>
                100m,

            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Invalid semester type.")
        };
    }


    // =========================================================
    // GET SEMESTER NAME
    // =========================================================

    private static string GetSemesterName(
        SemesterType type)
    {
        return type switch
        {
            SemesterType.MidSemester =>
                "Mid Semester",

            SemesterType.FirstSemester =>
                "First Semester",

            SemesterType.QuarterSemester =>
                "Quarter Semester",

            SemesterType.SecondSemester =>
                "Second Semester",

            _ => type.ToString()
        };
    }


    // =========================================================
    // MAP TO DTO
    // =========================================================

    private static SemesterResponseDto MapToDto(
        Semester semester,
        string academicYearName)
    {
        return new SemesterResponseDto
        {
            Id = semester.Id,

            Type = semester.Type,

            MaximumMark =
                semester.MaximumMark,

            AcademicYearId =
                semester.AcademicYearId,

            AcademicYearName =
                academicYearName,

            IsCurrent =
                semester.IsCurrent,

            IsActive =
                semester.IsActive
        };
    }
}