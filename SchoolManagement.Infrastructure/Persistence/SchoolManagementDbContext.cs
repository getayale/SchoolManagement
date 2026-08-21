using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Identity;

namespace SchoolManagement.Infrastructure.Persistence;

public class SchoolManagementDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public SchoolManagementDbContext(
        DbContextOptions<SchoolManagementDbContext> options)
        : base(options)
    {
    }


    // DbSets


    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<ClassSection> ClassSections => Set<ClassSection>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    public DbSet<SubjectAssignment> SubjectAssignments
        => Set<SubjectAssignment>();

    public DbSet<Attendance> Attendances
        => Set<Attendance>();

    public DbSet<Assessment> Assessments
        => Set<Assessment>();

    public DbSet<StudentResult> StudentResults
        => Set<StudentResult>();

    public DbSet<Assignment> Assignments
        => Set<Assignment>();

    public DbSet<AssignmentSubmission> AssignmentSubmissions
        => Set<AssignmentSubmission>();

    public DbSet<LearningMaterial> LearningMaterials
        => Set<LearningMaterial>();

    public DbSet<ReportCard> ReportCards
        => Set<ReportCard>();

    public DbSet<SchoolFee> SchoolFees
        => Set<SchoolFee>();

    public DbSet<Announcement> Announcements
        => Set<Announcement>();

    public DbSet<SchoolEvent> SchoolEvents
        => Set<SchoolEvent>();

    public DbSet<Conversation> Conversations
        => Set<Conversation>();

    public DbSet<ConversationParticipant> ConversationParticipants
        => Set<ConversationParticipant>();

    public DbSet<Message> Messages
        => Set<Message>();

    public DbSet<StudentParent> StudentParents
        => Set<StudentParent>();
public DbSet<StudentDocument> StudentDocuments
    => Set<StudentDocument>();

    // Model Configuration


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureEnrollment(modelBuilder);
        ConfigureClassSection(modelBuilder);
        ConfigureSubjectAssignment(modelBuilder);
        ConfigureAttendance(modelBuilder);
        ConfigureSemester(modelBuilder);
        ConfigureAssessment(modelBuilder);
        ConfigureStudentResult(modelBuilder);
        ConfigureAssignment(modelBuilder);
        ConfigureAssignmentSubmission(modelBuilder);
        ConfigureLearningMaterial(modelBuilder);
        ConfigureReportCard(modelBuilder);
        ConfigureSchoolFee(modelBuilder);
        ConfigureConversation(modelBuilder);
        ConfigureConversationParticipant(modelBuilder);
        ConfigureStudentParent(modelBuilder);
        ConfigureStudent(modelBuilder);
         ConfigureStudentDocument(modelBuilder);
         ConfigureTeacher(modelBuilder);

        
    }

    //student
 private static void ConfigureStudent(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Student>(entity =>
    {
        entity.Property(s => s.DateOfBirth)
            .HasColumnType("date");

        entity.Property(s => s.AdmissionDate)
            .HasColumnType("date");

        entity.HasIndex(s => s.Email)
            .IsUnique();
        entity.Property(s=>s.Version)
              .HasColumnName("xmin")
              .IsRowVersion();  
     entity.Property(s => s.NationalIdNumber)
               .HasMaxLength(16);

    entity.HasIndex(s => s.NationalIdNumber)
            .IsUnique()
             .HasFilter("\"NationalIdNumber\" IS NOT NULL");  
    });
}
// student document
private static void ConfigureStudentDocument(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<StudentDocument>(entity =>
    {
        entity.HasKey(d => d.Id);

        entity.Property(d => d.DocumentType)
            .IsRequired();

        entity.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(255);

        entity.Property(d => d.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(d => d.FileSize)
            .IsRequired();

        entity.Property(d => d.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        entity.Property(d => d.UploadedAt)
            .IsRequired();

        entity.HasOne(d => d.Student)
            .WithMany(s => s.Documents)
            .HasForeignKey(d => d.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(d => new
        {
            d.StudentId,
            d.DocumentType
        });
    });
}
    


    // Enrollment


    private static void ConfigureEnrollment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.AcademicYear)
            .WithMany(a => a.Enrollments)
            .HasForeignKey(e => e.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.ClassSection)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.ClassSectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }


    // Class Section


   // class section
private static void ConfigureClassSection(
    ModelBuilder modelBuilder)
{
    modelBuilder.Entity<ClassSection>(entity =>
    {
        entity.Property(c => c.SectionName)
            .IsRequired()
            .HasMaxLength(50);

        entity.Property(c => c.Capacity)
            .IsRequired();

        entity.HasOne(c => c.Grade)
            .WithMany(g => g.ClassSections)
            .HasForeignKey(c => c.GradeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(c => c.AcademicYear)
            .WithMany()
            .HasForeignKey(c => c.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(c => c.HomeroomTeacher)
               .WithMany()
            .HasForeignKey(c => c.HomeroomTeacherId)
    .OnDelete(DeleteBehavior.SetNull);

        entity.HasIndex(c => new
        {
            c.AcademicYearId,
            c.GradeId,
            c.SectionName
        })
        .IsUnique();
    });
}

    // Subject Assignment


    private static void ConfigureSubjectAssignment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SubjectAssignment>()
            .HasOne(sa => sa.Teacher)
            .WithMany(t => t.SubjectAssignments)
            .HasForeignKey(sa => sa.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SubjectAssignment>()
            .HasOne(sa => sa.Subject)
            .WithMany(s => s.SubjectAssignments)
            .HasForeignKey(sa => sa.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SubjectAssignment>()
            .HasOne(sa => sa.ClassSection)
            .WithMany(c => c.SubjectAssignments)
            .HasForeignKey(sa => sa.ClassSectionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SubjectAssignment>()
            .HasOne(sa => sa.AcademicYear)
            .WithMany(a => a.SubjectAssignments)
            .HasForeignKey(sa => sa.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);
    }


    // Attendance


    private static void ConfigureAttendance(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Student)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Enrollment)
            .WithMany(e => e.Attendances)
            .HasForeignKey(a => a.EnrollmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.SubjectAssignment)
            .WithMany()
            .HasForeignKey(a => a.SubjectAssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Daily attendance

        modelBuilder.Entity<Attendance>()
            .HasIndex(a => new
            {
                a.StudentId,
                a.Date,
                a.Type
            })
            .IsUnique()
            .HasFilter("\"SubjectAssignmentId\" IS NULL");

        // Subject attendance

        modelBuilder.Entity<Attendance>()
            .HasIndex(a => new
            {
                a.StudentId,
                a.Date,
                a.SubjectAssignmentId
            })
            .IsUnique()
            .HasFilter("\"SubjectAssignmentId\" IS NOT NULL");
    }


    // Semester


    private static void ConfigureSemester(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Semester>()
            .HasOne(s => s.AcademicYear)
            .WithMany(a => a.Semesters)
            .HasForeignKey(s => s.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);
    }


    // Assessment


    private static void ConfigureAssessment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assessment>()
            .HasOne(a => a.Semester)
            .WithMany(s => s.Assessments)
            .HasForeignKey(a => a.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Assessment>()
            .HasOne(a => a.SubjectAssignment)
            .WithMany(sa => sa.Assessments)
            .HasForeignKey(a => a.SubjectAssignmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }


    // Student Result


    private static void ConfigureStudentResult(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudentResult>()
            .HasOne(sr => sr.Student)
            .WithMany(s => s.StudentResults)
            .HasForeignKey(sr => sr.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentResult>()
            .HasOne(sr => sr.Assessment)
            .WithMany(a => a.StudentResults)
            .HasForeignKey(sr => sr.AssessmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // One result per student per assessment

        modelBuilder.Entity<StudentResult>()
            .HasIndex(sr => new
            {
                sr.StudentId,
                sr.AssessmentId
            })
            .IsUnique();
    }



    // Assignment


    private static void ConfigureAssignment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.SubjectAssignment)
            .WithMany(sa => sa.Assignments)
            .HasForeignKey(a => a.SubjectAssignmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }


    // Assignment Submission


    private static void ConfigureAssignmentSubmission(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssignmentSubmission>()
            .HasOne(s => s.Student)
            .WithMany(s => s.AssignmentSubmissions)
            .HasForeignKey(s => s.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssignmentSubmission>()
            .HasOne(s => s.Assignment)
            .WithMany(a => a.Submissions)
            .HasForeignKey(s => s.AssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // One submission per student per assignment

        modelBuilder.Entity<AssignmentSubmission>()
            .HasIndex(s => new
            {
                s.AssignmentId,
                s.StudentId
            })
            .IsUnique();
    }


    // Learning Material


    private static void ConfigureLearningMaterial(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LearningMaterial>()
            .HasOne(lm => lm.SubjectAssignment)
            .WithMany(sa => sa.LearningMaterials)
            .HasForeignKey(lm => lm.SubjectAssignmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }


    // Report Card


    private static void ConfigureReportCard(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReportCard>()
            .HasOne(r => r.Student)
            .WithMany(s => s.ReportCards)
            .HasForeignKey(r => r.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReportCard>()
            .HasOne(r => r.Enrollment)
            .WithMany(e => e.ReportCards)
            .HasForeignKey(r => r.EnrollmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReportCard>()
            .HasOne(r => r.Semester)
            .WithMany(s => s.ReportCards)
            .HasForeignKey(r => r.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        // One report card per student per semester

        modelBuilder.Entity<ReportCard>()
            .HasIndex(r => new
            {
                r.StudentId,
                r.SemesterId
            })
            .IsUnique();
    }


    // School Fee


    private static void ConfigureSchoolFee(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SchoolFee>()
            .HasOne(f => f.Student)
            .WithMany(s => s.SchoolFees)
            .HasForeignKey(f => f.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SchoolFee>()
            .HasOne(f => f.Semester)
            .WithMany(s => s.SchoolFees)
            .HasForeignKey(f => f.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        // One fee record per student,
        // per semester, per fee type

        modelBuilder.Entity<SchoolFee>()
            .HasIndex(f => new
            {
                f.StudentId,
                f.SemesterId,
                f.FeeType
            })
            .IsUnique();
    }


    // Conversation


    private static void ConfigureConversation(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Conversation>()
            .HasMany(c => c.Participants)
            .WithOne(p => p.Conversation)
            .HasForeignKey(p => p.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Conversation>()
            .HasMany(c => c.Messages)
            .WithOne(m => m.Conversation)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }


    // Conversation Participant


    private static void ConfigureConversationParticipant(
        ModelBuilder modelBuilder)
    {
        // One participant per user in a conversation

        modelBuilder.Entity<ConversationParticipant>()
            .HasIndex(p => new
            {
                p.ConversationId,
                p.UserId
            })
            .IsUnique();
    }


    // Student Parent


    private static void ConfigureStudentParent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudentParent>()
            .HasOne(sp => sp.Student)
            .WithMany()
            .HasForeignKey(sp => sp.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentParent>()
            .HasOne(sp => sp.Parent)
            .WithMany()
            .HasForeignKey(sp => sp.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // One parent relationship per student

        modelBuilder.Entity<StudentParent>()
            .HasIndex(sp => new
            {
                sp.StudentId,
                sp.ParentId
            })
            .IsUnique();
    }
   

    // grade
private static void ConfigureGrade(
    ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Grade>(entity =>
    {
        entity.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(50);

        entity.Property(g => g.Level)
            .IsRequired();

        entity.HasIndex(g => g.Level)
            .IsUnique();
    });
}

// academic year
private static void ConfigureAcademicYear(
    ModelBuilder modelBuilder)
{
    modelBuilder.Entity<AcademicYear>(entity =>
    {
        entity.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(20);

        entity.Property(a => a.StartDate)
            .HasColumnType("date");

        entity.Property(a => a.EndDate)
            .HasColumnType("date");

        entity.HasIndex(a => a.Name)
            .IsUnique();
    });
}

//teachers

private static void ConfigureTeacher(
    ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Teacher>(entity =>
    {
        // =====================================================
        // IDENTIFICATION
        // =====================================================

        entity.Property(t => t.TeacherCode)
            .IsRequired()
            .HasMaxLength(20);

        entity.HasIndex(t => t.TeacherCode)
            .IsUnique();


        // =====================================================
        // PERSONAL INFORMATION
        // =====================================================

        entity.Property(t => t.FullName)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(t => t.Gender)
            .IsRequired()
            .HasMaxLength(20);

        entity.Property(t => t.DateOfBirth)
            .HasColumnType("date");

        entity.Property(t => t.PhoneNumber)
            .HasMaxLength(20);

        entity.Property(t => t.Email)
            .HasMaxLength(150);

        entity.Property(t => t.Address)
            .HasMaxLength(300);


        // =====================================================
        // EDUCATION
        // =====================================================

        entity.Property(t => t.UniversityOrCollege)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(t => t.Department)
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(t => t.Qualification)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(t => t.GraduationYear)
            .IsRequired();


        // =====================================================
        // PROFESSIONAL INFORMATION
        // =====================================================

        entity.Property(t => t.YearsOfExperience)
            .IsRequired();


        // =====================================================
        // EMPLOYMENT
        // =====================================================

        entity.Property(t => t.HireDate)
            .HasColumnType("date");

        entity.Property(t => t.IsActive)
            .IsRequired();
//document
entity.Property(t => t.ProfilePhotoUrl)
    .HasMaxLength(500);

entity.Property(t => t.EducationDocumentUrl)
    .HasMaxLength(500);

entity.Property(t => t.ExperienceDocumentUrl)
    .HasMaxLength(500);

        // =====================================================
        // RELATIONSHIPS
        // =====================================================

        entity.HasMany(t => t.HomeroomSections)
            .WithOne(s => s.HomeroomTeacher)
            .HasForeignKey(s => s.HomeroomTeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasMany(t => t.SubjectAssignments)
            .WithOne(sa => sa.Teacher)
            .HasForeignKey(sa => sa.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    });
}
}