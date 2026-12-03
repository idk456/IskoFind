using System.ComponentModel.DataAnnotations;

namespace IskoFind.Models.Entities;

public class Message
{
    public int MessageId { get; set; }

    public int ConversationId { get; set; }

    public string SenderId { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string MessageContent { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; }

    public Conversation Conversation { get; set; } = null!;

    public ApplicationUser Sender { get; set; } = null!;
}