namespace GuialetoAgent.Domain.Entities;

public class Lead
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty; // Where the lead comes from (e.g. Instagram DM)
    public string SourceHandle { get; set; } = string.Empty; // Username/Handle
    public DateTime LastInteractionAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "New"; // New, Engaged, Converted
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
