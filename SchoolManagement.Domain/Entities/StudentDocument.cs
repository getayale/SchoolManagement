using SchoolManagement.Domain.Entities.Enums;
namespace SchoolManagement.Domain.Entities;

public class StudentDocument
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public StudentDocumentType DocumentType { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public string FilePath { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public Guid? UploadedBy { get; set; }
}