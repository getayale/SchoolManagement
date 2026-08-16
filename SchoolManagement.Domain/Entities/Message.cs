namespace SchoolManagement.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsDeleted { get; set; }

       public Guid ConversationId { get; set; }

    public Conversation Conversation { get; set; } = null!;


    public bool IsRead { get; set; }
}