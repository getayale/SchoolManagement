using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.AcademicYears.Commands;
using SchoolManagement.Application.AcademicYears.DTOs;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class AcademicYearService : IAcademicYearService
{
    private readonly SchoolManagementDbContext _context;

    public AcademicYearService(
        SchoolManagementDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<AcademicYearResponseDto> CreateAsync(
        CreateAcademicYearCommand request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();

        ValidateDates(
            request.StartDate,
            request.EndDate);

        var exists = await _context.AcademicYears
            .AnyAsync(
                x => x.Name == name,
                cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException(
                $"Academic year '{name}' already exists.");
        }

        var academicYear = new AcademicYear
        {
            Id = Guid.NewGuid(),

            Name = name,

            StartDate = request.StartDate,

            EndDate = request.EndDate,

            IsCurrent = false,

            IsActive = true
        };

        _context.AcademicYears.Add(academicYear);

        await _context.SaveChangesAsync(
            cancellationToken);

        return MapToDto(academicYear);
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<IReadOnlyList<AcademicYearResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.AcademicYears
            .AsNoTracking()
            .OrderByDescending(x => x.StartDate)
            .Select(x => new AcademicYearResponseDto
            {
                Id = x.Id,

                Name = x.Name,

                StartDate = x.StartDate,

                EndDate = x.EndDate,

                IsCurrent = x.IsCurrent,

                IsActive = x.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<AcademicYearResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.AcademicYears
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new AcademicYearResponseDto
            {
                Id = x.Id,

                Name = x.Name,

                StartDate = x.StartDate,

                EndDate = x.EndDate,

                IsCurrent = x.IsCurrent,

                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<AcademicYearResponseDto?> UpdateAsync(
        Guid id,
        UpdateAcademicYearCommand request,
        CancellationToken cancellationToken = default)
    {
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (academicYear is null)
        {
            return null;
        }

        var name = request.Name.Trim();

        ValidateDates(
            request.StartDate,
            request.EndDate);

        var duplicate = await _context.AcademicYears
            .AnyAsync(
                x =>
                    x.Id != id &&
                    x.Name == name,
                cancellationToken);

        if (duplicate)
        {
            throw new InvalidOperationException(
                $"Academic year '{name}' already exists.");
        }

        academicYear.Name = name;

        academicYear.StartDate =
            request.StartDate;

        academicYear.EndDate =
            request.EndDate;

        await _context.SaveChangesAsync(
            cancellationToken);

        return MapToDto(academicYear);
    }

    // =========================================================
    // SET CURRENT
    // =========================================================

    public async Task<bool> SetCurrentAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (academicYear is null)
        {
            return false;
        }

        if (!academicYear.IsActive)
        {
            throw new InvalidOperationException(
                "An inactive academic year cannot be set as current.");
        }

        var currentYears = await _context.AcademicYears
            .Where(x =>
                x.IsCurrent &&
                x.Id != id)
            .ToListAsync(cancellationToken);

        foreach (var year in currentYears)
        {
            year.IsCurrent = false;
        }

        academicYear.IsCurrent = true;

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
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (academicYear is null)
        {
            return false;
        }

        if (!isActive &&
            academicYear.IsCurrent)
        {
            throw new InvalidOperationException(
                "The current academic year cannot be deactivated.");
        }

        academicYear.IsActive = isActive;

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
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (academicYear is null)
        {
            return false;
        }

        if (academicYear.IsCurrent)
        {
            throw new InvalidOperationException(
                "The current academic year cannot be deleted.");
        }

        // -----------------------------------------------------
        // Protect semesters
        // -----------------------------------------------------

        var hasSemesters = await _context.Semesters
            .AnyAsync(
                x => x.AcademicYearId == id,
                cancellationToken);

        if (hasSemesters)
        {
            throw new InvalidOperationException(
                "This academic year cannot be deleted because it contains semesters.");
        }

        // -----------------------------------------------------
        // Protect enrollments
        // -----------------------------------------------------

        var hasEnrollments = await _context.Enrollments
            .AnyAsync(
                x => x.AcademicYearId == id,
                cancellationToken);

        if (hasEnrollments)
        {
            throw new InvalidOperationException(
                "This academic year cannot be deleted because it contains student enrollments.");
        }

        // -----------------------------------------------------
        // Protect subject assignments
        // -----------------------------------------------------

        var hasSubjectAssignments =
            await _context.SubjectAssignments
                .AnyAsync(
                    x => x.AcademicYearId == id,
                    cancellationToken);

        if (hasSubjectAssignments)
        {
            throw new InvalidOperationException(
                "This academic year cannot be deleted because it contains subject assignments.");
        }

        // -----------------------------------------------------
        // Protect class sections
        // -----------------------------------------------------

        var hasClassSections =
            await _context.ClassSections
                .AnyAsync(
                    x => x.AcademicYearId == id,
                    cancellationToken);

        if (hasClassSections)
        {
            throw new InvalidOperationException(
                "This academic year cannot be deleted because it contains class sections.");
        }

        _context.AcademicYears.Remove(
            academicYear);

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    // =========================================================
    // VALIDATION
    // =========================================================

    private static void ValidateDates(
        DateOnly startDate,
        DateOnly endDate)
    {
        if (endDate <= startDate)
        {
            throw new ArgumentException(
                "End date must be after start date.");
        }
    }

    // =========================================================
    // MAPPING
    // =========================================================

    private static AcademicYearResponseDto MapToDto(
        AcademicYear academicYear)
    {
        return new AcademicYearResponseDto
        {
            Id = academicYear.Id,

            Name = academicYear.Name,

            StartDate = academicYear.StartDate,

            EndDate = academicYear.EndDate,

            IsCurrent = academicYear.IsCurrent,

            IsActive = academicYear.IsActive
        };
    }
}