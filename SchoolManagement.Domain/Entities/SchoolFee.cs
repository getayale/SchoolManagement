using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class SchoolFee
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public Guid SemesterId { get; set; }

    public Semester Semester { get; set; } = null!;

    public FeeType FeeType { get; set; }

    public bool IsPaid { get; set; }

    public DateTime? PaidDate { get; set; }

    public string? Remark { get; set; }
}