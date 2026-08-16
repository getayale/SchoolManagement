using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class Attendance
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public DateTime Date { get; set; }

    public AttendanceType Type { get; set; }

    public Guid? SubjectAssignmentId { get; set; }

    public SubjectAssignment? SubjectAssignment { get; set; }

    public bool IsPresent { get; set; }

    public string? Remark { get; set; }

    public Guid EnrollmentId { get; set; }

public Enrollment Enrollment { get; set; } = null!;
}