namespace GuialetoAgent.Domain.Entities;

public enum MessageDirection
{
    Inbound,
    Outbound
}

public class Message
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LeadId { get; set; }
    public Lead Lead { get; set; } = null!;
    
    public string Content { get; set; } = string.Empty;
    public MessageDirection Direction { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsAiGenerated { get; set; } = false;
    public bool NeedsHumanApproval { get; set; } = false;
    public bool IsApproved { get; set; } = false;
}
