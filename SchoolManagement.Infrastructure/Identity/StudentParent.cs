using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Infrastructure.Identity;

public class StudentParent
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public Guid ParentId { get; set; }

    public ApplicationUser Parent { get; set; } = null!;

    public bool IsPrimary { get; set; }

    public string? Relationship { get; set; }
}