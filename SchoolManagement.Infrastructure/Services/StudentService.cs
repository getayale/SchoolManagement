using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Students.DTOs;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Application.Common.Models;
using SchoolManagement.Application.Common.Exceptions;

namespace SchoolManagement.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly SchoolManagementDbContext _context;

    public StudentService(SchoolManagementDbContext context)
    {
        _context = context;
    }

    public async Task<StudentResponseDto> CreateAsync(
        CreateStudentDto dto,
        CancellationToken cancellationToken)
    {


        if (!string.IsNullOrWhiteSpace(dto.Email))
{
    var emailExists = await _context.Students
        .AnyAsync(
            s => s.Email == dto.Email,
            cancellationToken);

    if (emailExists)
    {
        throw new DuplicateStudentException(
            $"A student with email '{dto.Email}' already exists.");
    }
}
        var currentYear = DateTime.UtcNow.Year;

        var lastStudent = await _context.Students
            .Where(s =>s.StudentCode.StartsWith(
                    $"STU-{currentYear}-"))
            .OrderByDescending(s => s.StudentCode)
            .FirstOrDefaultAsync(cancellationToken);

        var nextNumber = 1;

        if (lastStudent is not null)
        {
            var lastNumber = int.Parse(
                lastStudent.StudentCode.Split('-')[2]);

            nextNumber = lastNumber + 1;
        }

        var studentCode =
            $"STU-{currentYear}-{nextNumber:D6}";

        var student = new Student
        {
            Id = Guid.NewGuid(),

            StudentCode = studentCode,

            FullName = dto.FullName,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,

            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Address = dto.Address,
            NationalIdNumber = dto.NationalIdNumber,
            AdmissionType = dto.AdmissionType,

            FatherName = dto.FatherName,
            FatherPhone = dto.FatherPhone,
            FatherEmail = dto.FatherEmail,

            MotherName = dto.MotherName,
            MotherPhone = dto.MotherPhone,
            MotherEmail = dto.MotherEmail,

            GuardianName = dto.GuardianName,
            GuardianPhone = dto.GuardianPhone,
            GuardianEmail = dto.GuardianEmail,

            AdmissionDate = dto.AdmissionDate,
           

            Status = StudentStatus.Active,
            IsActive = true
        };

        _context.Students.Add(student);

        await _context.SaveChangesAsync(cancellationToken);

        return new StudentResponseDto
        {
            Id = student.Id,

            StudentCode = student.StudentCode,

            FullName = student.FullName,
            Gender = student.Gender,
            DateOfBirth = student.DateOfBirth,

            PhoneNumber = student.PhoneNumber,
            Email = student.Email,
            Address = student.Address,
            NationalIdNumber =student.NationalIdNumber,

            AdmissionType = student.AdmissionType,

            FatherName = student.FatherName,
            FatherPhone = student.FatherPhone,
            FatherEmail = student.FatherEmail,

            MotherName = student.MotherName,
            MotherPhone = student.MotherPhone,
            MotherEmail = student.MotherEmail,

            GuardianName = student.GuardianName,
            GuardianPhone = student.GuardianPhone,
            GuardianEmail = student.GuardianEmail,

            AdmissionDate = student.AdmissionDate,

            Status = student.Status.ToString(),
            IsActive = student.IsActive
        };
    }

    public async Task<PagedResult<StudentResponseDto>> GetAllAsync(
    int page,
    int pageSize,
    string? search,
    string? sortBy,
    string? sortOrder,
    CancellationToken cancellationToken)
{
    // Pagination limits
    if (page < 1)
        page = 1;

    if (pageSize < 1)
        pageSize = 10;

    if (pageSize > 50)
        pageSize = 50;

    var query = _context.Students
        .AsNoTracking()
        .AsQueryable();

    // Filtering / Search
    if (!string.IsNullOrWhiteSpace(search))
    {
        search = search.Trim();

        query = query.Where(s =>
            s.FullName.Contains(search) ||
            s.StudentCode.Contains(search) ||
            (s.Email != null && s.Email.Contains(search)) ||
            (s.PhoneNumber != null && s.PhoneNumber.Contains(search)));
    }

    // Total count BEFORE pagination
    var totalCount = await query.CountAsync(
        cancellationToken);

    // Sorting
    var descending =
        string.Equals(
            sortOrder,
            "desc",
            StringComparison.OrdinalIgnoreCase);

    if (!string.IsNullOrWhiteSpace(sortBy))
    {
        sortBy = sortBy.Trim().ToLower();

        query = sortBy switch
        {
            "fullname" =>
                descending
                    ? query.OrderByDescending(s => s.FullName)
                    : query.OrderBy(s => s.FullName),

            "studentcode" =>
                descending
                    ? query.OrderByDescending(s => s.StudentCode)
                    : query.OrderBy(s => s.StudentCode),

            "dateofbirth" =>
                descending
                    ? query.OrderByDescending(s => s.DateOfBirth)
                    : query.OrderBy(s => s.DateOfBirth),

            "admissiondate" =>
                descending
                    ? query.OrderByDescending(s => s.AdmissionDate)
                    : query.OrderBy(s => s.AdmissionDate),

            _ =>
                query.OrderBy(s => s.StudentCode)
        };
    }
    else
    {
        query = query.OrderBy(s => s.StudentCode);
    }

    // Pagination
    var students = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);

    // Mapping + HATEOAS
    var result = students.Select(student =>
        new StudentResponseDto
        {
            Id = student.Id,

            StudentCode = student.StudentCode,

            FullName = student.FullName,
            Gender = student.Gender,
            DateOfBirth = student.DateOfBirth,

            PhoneNumber = student.PhoneNumber,
            Email = student.Email,
            Address = student.Address,
            NationalIdNumber = student.NationalIdNumber,
            AdmissionType = student.AdmissionType,

            FatherName = student.FatherName,
            FatherPhone = student.FatherPhone,
            FatherEmail = student.FatherEmail,

            MotherName = student.MotherName,
            MotherPhone = student.MotherPhone,
            MotherEmail = student.MotherEmail,

            GuardianName = student.GuardianName,
            GuardianPhone = student.GuardianPhone,
            GuardianEmail = student.GuardianEmail,
             Version = student.Version,

            AdmissionDate = student.AdmissionDate,
            

            Status = student.Status.ToString(),
            IsActive = student.IsActive,

            Links = new List<LinkDto>
            {
                new LinkDto
                {
                    Rel = "self",
                    Href = $"/api/registrar/students/{student.Id}",
                    Method = "GET"
                },

                new LinkDto
                {
                    Rel = "update",
                    Href = $"/api/registrar/students/{student.Id}",
                    Method = "PUT"
                },

                new LinkDto
                {
                    Rel = "delete",
                    Href = $"/api/registrar/students/{student.Id}",
                    Method = "DELETE"
                }
            }
        })
        .ToList();

    return new PagedResult<StudentResponseDto>
    {
        Items = result,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
    };
}

public async Task<StudentResponseDto?> GetByIdAsync(
    Guid id,
    CancellationToken cancellationToken)
{
    var student = await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(
            s => s.Id == id,
            cancellationToken);

    if (student is null)
        return null;

    return new StudentResponseDto
    {
        Id = student.Id,

        StudentCode = student.StudentCode,

        FullName = student.FullName,
        Gender = student.Gender,
        DateOfBirth = student.DateOfBirth,

        PhoneNumber = student.PhoneNumber,
        Email = student.Email,
        Address = student.Address,
        NationalIdNumber = student.NationalIdNumber,
         AdmissionType = student.AdmissionType,

        FatherName = student.FatherName,
        FatherPhone = student.FatherPhone,
        FatherEmail = student.FatherEmail,

        MotherName = student.MotherName,
        MotherPhone = student.MotherPhone,
        MotherEmail = student.MotherEmail,

        GuardianName = student.GuardianName,
        GuardianPhone = student.GuardianPhone,
        GuardianEmail = student.GuardianEmail,

        AdmissionDate = student.AdmissionDate,
         Version = student.Version,

        Status = student.Status.ToString(),
        IsActive = student.IsActive,

        Links = new List<LinkDto>
        {
            new LinkDto
            {
                Rel = "self",
                Href = $"/api/registrar/students/{student.Id}",
                Method = "GET"
            },

            new LinkDto
            {
                Rel = "update",
                Href = $"/api/registrar/students/{student.Id}",
                Method = "PUT"
            },

            new LinkDto
            {
                Rel = "delete",
                Href = $"/api/registrar/students/{student.Id}",
                Method = "DELETE"
            },

            new LinkDto
            {
                Rel = "students",
                Href = "/api/registrar/students",
                Method = "GET"
            }
        }
    };
}


public async Task<StudentResponseDto?> UpdateAsync(
    Guid id,
    UpdateStudentDto dto,
    uint version,
    CancellationToken cancellationToken)
{
    var student = await _context.Students
        .FirstOrDefaultAsync(
            s => s.Id == id,
            cancellationToken);

    if (student is null)
        return null;

    // Tell EF which version the registrar originally received
    _context.Entry(student)
        .Property(s => s.Version)
        .OriginalValue = version;

    student.FullName = dto.FullName;
    student.Gender = dto.Gender;
    student.DateOfBirth = dto.DateOfBirth;

    student.PhoneNumber = dto.PhoneNumber;
    student.Email = dto.Email;
    student.Address = dto.Address;
    student.NationalIdNumber = dto.NationalIdNumber;
     student.AdmissionType = dto.AdmissionType;

    student.FatherName = dto.FatherName;
    student.FatherPhone = dto.FatherPhone;
    student.FatherEmail = dto.FatherEmail;

    student.MotherName = dto.MotherName;
    student.MotherPhone = dto.MotherPhone;
    student.MotherEmail = dto.MotherEmail;

    student.GuardianName = dto.GuardianName;
    student.GuardianPhone = dto.GuardianPhone;
    student.GuardianEmail = dto.GuardianEmail;

    student.AdmissionDate = dto.AdmissionDate;

    try
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateConcurrencyException)
    {
        throw new StudentConcurrencyException(
            "The student was modified by another user. " +
            "Please retrieve the latest version and try again.");
    }

    return new StudentResponseDto
    {
        Id = student.Id,

        StudentCode = student.StudentCode,

        FullName = student.FullName,
        Gender = student.Gender,
        DateOfBirth = student.DateOfBirth,

        PhoneNumber = student.PhoneNumber,
        Email = student.Email,
        Address = student.Address,
        NationalIdNumber = student.NationalIdNumber,
        AdmissionType = student.AdmissionType,

        FatherName = student.FatherName,
        FatherPhone = student.FatherPhone,
        FatherEmail = student.FatherEmail,

        MotherName = student.MotherName,
        MotherPhone = student.MotherPhone,
        MotherEmail = student.MotherEmail,

        GuardianName = student.GuardianName,
        GuardianPhone = student.GuardianPhone,
        GuardianEmail = student.GuardianEmail,

        AdmissionDate = student.AdmissionDate,

        Status = student.Status.ToString(),
        IsActive = student.IsActive,

        Version = student.Version,

        Links = new List<LinkDto>
        {
            new LinkDto
            {
                Rel = "self",
                Href = $"/api/registrar/students/{student.Id}",
                Method = "GET"
            },

            new LinkDto
            {
                Rel = "update",
                Href = $"/api/registrar/students/{student.Id}",
                Method = "PUT"
            },

            new LinkDto
            {
                Rel = "delete",
                Href = $"/api/registrar/students/{student.Id}",
                Method = "DELETE"
            },

            new LinkDto
            {
                Rel = "students",
                Href = "/api/registrar/students",
                Method = "GET"
            }
        }
    };
}
public async Task<bool> DeleteAsync(
    Guid id,
    CancellationToken cancellationToken)
{
    var student = await _context.Students
        .FirstOrDefaultAsync(
            s => s.Id == id,
            cancellationToken);

    if (student is null)
        return false;

    student.IsActive = false;

    await _context.SaveChangesAsync(cancellationToken);

    return true;
}


}