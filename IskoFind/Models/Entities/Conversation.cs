namespace IskoFind.Models.Entities;

public class Conversation
{
    public int ConversationId { get; set; }

    public int ItemId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Item Item { get; set; } = null!;

    public ICollection<ConversationParticipant> Participants { get; set; }
        = new List<ConversationParticipant>();

    public ICollection<Message> Messages { get; set; }
        = new List<Message>();
}