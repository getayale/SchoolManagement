using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Grades.Commands;
using SchoolManagement.Application.Grades.DTOs;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class GradeService : IGradeService
{
    private readonly SchoolManagementDbContext _context;

    public GradeService(
        SchoolManagementDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // CREATE
    // =========================================================

    public async Task<GradeResponseDto> CreateAsync(
        CreateGradeCommand request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();

        // -----------------------------------------------------
        // Validate Level
        // -----------------------------------------------------

        if (request.Level < 1 || request.Level > 12)
        {
            throw new ArgumentException(
                "Grade level must be between 1 and 12.");
        }

        // -----------------------------------------------------
        // Validate Name
        // -----------------------------------------------------

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Grade name is required.");
        }

        if (name.Length > 100)
        {
            throw new ArgumentException(
                "Grade name cannot exceed 100 characters.");
        }

        // -----------------------------------------------------
        // Check Duplicate Level
        // -----------------------------------------------------

        var levelExists = await _context.Grades
            .AnyAsync(
                x => x.Level == request.Level,
                cancellationToken);

        if (levelExists)
        {
            throw new InvalidOperationException(
                $"Grade level {request.Level} already exists.");
        }

        // -----------------------------------------------------
        // Check Duplicate Name
        // -----------------------------------------------------

        var nameExists = await _context.Grades
            .AnyAsync(
                x => x.Name.ToLower() == name.ToLower(),
                cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException(
                $"Grade '{name}' already exists.");
        }

        // -----------------------------------------------------
        // Create
        // -----------------------------------------------------

        var grade = new Grade
        {
            Id = Guid.NewGuid(),

            Level = request.Level,

            Name = name,

            IsActive = true
        };

        _context.Grades.Add(grade);

        await _context.SaveChangesAsync(
            cancellationToken);

        return await MapToDto(
            grade,
            cancellationToken);
    }

    // =========================================================
    // GET ALL
    // =========================================================

    public async Task<IReadOnlyList<GradeResponseDto>> GetAllAsync(
        bool activeOnly = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Grades
            .AsNoTracking()
            .Include(x => x.ClassSections)
            .AsQueryable();

        if (activeOnly)
        {
            query = query.Where(
                x => x.IsActive);
        }

        var grades = await query
            .OrderBy(x => x.Level)
            .ToListAsync(cancellationToken);

        return grades
            .Select(x => new GradeResponseDto
            {
                Id = x.Id,

                Level = x.Level,

                Name = x.Name,

                IsActive = x.IsActive,

                SectionCount =
                    x.ClassSections.Count
            })
            .ToList();
    }

    // =========================================================
    // GET BY ID
    // =========================================================

    public async Task<GradeResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var grade = await _context.Grades
            .AsNoTracking()
            .Include(x => x.ClassSections)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (grade is null)
        {
            return null;
        }

        return new GradeResponseDto
        {
            Id = grade.Id,

            Level = grade.Level,

            Name = grade.Name,

            IsActive = grade.IsActive,

            SectionCount =
                grade.ClassSections.Count
        };
    }

    // =========================================================
    // UPDATE
    // =========================================================

    public async Task<GradeResponseDto?> UpdateAsync(
        Guid id,
        UpdateGradeCommand request,
        CancellationToken cancellationToken = default)
    {
        var grade = await _context.Grades
            .Include(x => x.ClassSections)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (grade is null)
        {
            return null;
        }

        var name = request.Name.Trim();

        // -----------------------------------------------------
        // Validate Level
        // -----------------------------------------------------

        if (request.Level < 1 || request.Level > 12)
        {
            throw new ArgumentException(
                "Grade level must be between 1 and 12.");
        }

        // -----------------------------------------------------
        // Validate Name
        // -----------------------------------------------------

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Grade name is required.");
        }

        if (name.Length > 100)
        {
            throw new ArgumentException(
                "Grade name cannot exceed 100 characters.");
        }

        // -----------------------------------------------------
        // Check Duplicate Level
        // -----------------------------------------------------

        var levelExists = await _context.Grades
            .AnyAsync(
                x =>
                    x.Id != id &&
                    x.Level == request.Level,
                cancellationToken);

        if (levelExists)
        {
            throw new InvalidOperationException(
                $"Grade level {request.Level} already exists.");
        }

        // -----------------------------------------------------
        // Check Duplicate Name
        // -----------------------------------------------------

        var nameExists = await _context.Grades
            .AnyAsync(
                x =>
                    x.Id != id &&
                    x.Name.ToLower() ==
                        name.ToLower(),
                cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException(
                $"Grade '{name}' already exists.");
        }

        // -----------------------------------------------------
        // Update
        // -----------------------------------------------------

        grade.Level = request.Level;

        grade.Name = name;

        await _context.SaveChangesAsync(
            cancellationToken);

        return new GradeResponseDto
        {
            Id = grade.Id,

            Level = grade.Level,

            Name = grade.Name,

            IsActive = grade.IsActive,

            SectionCount =
                grade.ClassSections.Count
        };
    }

    // =========================================================
    // ACTIVATE / DEACTIVATE
    // =========================================================

    public async Task<bool> SetActiveAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var grade = await _context.Grades
            .Include(x => x.ClassSections)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (grade is null)
        {
            return false;
        }

        // -----------------------------------------------------
        // Deactivating
        // -----------------------------------------------------

        if (!isActive)
        {
            var hasActiveSections =
                grade.ClassSections
                    .Any(x => x.IsActive);

            if (hasActiveSections)
            {
                throw new InvalidOperationException(
                    "This grade cannot be deactivated because it has active class sections.");
            }
        }

        grade.IsActive = isActive;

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
        var grade = await _context.Grades
            .Include(x => x.ClassSections)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (grade is null)
        {
            return false;
        }

        // -----------------------------------------------------
        // Do not delete grade with sections
        // -----------------------------------------------------

        if (grade.ClassSections.Any())
        {
            throw new InvalidOperationException(
                "This grade cannot be deleted because it has class sections.");
        }

        _context.Grades.Remove(grade);

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    // =========================================================
    // MAP
    // =========================================================

    private async Task<GradeResponseDto> MapToDto(
        Grade grade,
        CancellationToken cancellationToken)
    {
        var sectionCount = await _context.ClassSections
            .CountAsync(
                x => x.GradeId == grade.Id,
                cancellationToken);

        return new GradeResponseDto
        {
            Id = grade.Id,

            Level = grade.Level,

            Name = grade.Name,

            IsActive = grade.IsActive,

            SectionCount = sectionCount
        };
    }
}