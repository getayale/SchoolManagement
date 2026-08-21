namespace SchoolManagement.Application.Registrar.DTOs;

public class RegistrarDashboardDto
{
    public int TotalStudents { get; set; }

    public int TotalEnrollments { get; set; }

    public int TotalTeachers { get; set; }

    public int TotalSections { get; set; }

    public int TotalSubjects { get; set; }

    public int PendingRegistrations { get; set; }

    public string? CurrentAcademicYear { get; set; }

    public string? CurrentSemester { get; set; }

    public IReadOnlyList<RegistrarGradeOverviewDto>
        AcademicOverview { get; set; }
        = [];

    public IReadOnlyList<RegistrarRecentActivityDto>
        RecentActivities { get; set; }
        = [];

    public IReadOnlyList<RegistrarUpcomingEventDto>
        UpcomingEvents { get; set; }
        = [];
}


public class RegistrarGradeOverviewDto
{
    public Guid GradeId { get; set; }

    public string Grade { get; set; } = string.Empty;

    public int Sections { get; set; }

    public int Students { get; set; }
}


public class RegistrarRecentActivityDto
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string Type { get; set; } = string.Empty;
}


public class RegistrarUpcomingEventDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string Type { get; set; } = string.Empty;
}