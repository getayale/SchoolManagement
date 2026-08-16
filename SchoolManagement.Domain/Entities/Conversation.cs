namespace SchoolManagement.Domain.Entities;

public class Conversation
{
    public Guid Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastMessageAt { get; set; }

    public bool IsActive { get; set; } = true;

      public ICollection<ConversationParticipant> Participants { get; set; }
        = new List<ConversationParticipant>();

    public ICollection<Message> Messages { get; set; }
        = new List<Message>();
}
