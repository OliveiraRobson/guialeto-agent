namespace GuialetoAgent.Domain.Entities;

public enum PostStatus
{
    PendingApproval,
    Approved,
    Published,
    Rejected
}

public class SocialPost
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string TargetPlatform { get; set; } = string.Empty; // Instagram, X, TikTok, Facebook
    public PostStatus Status { get; set; } = PostStatus.PendingApproval;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ScheduledFor { get; set; }
    public DateTime? PublishedAt { get; set; }

    // AI Agent decision metadata
    public string? PostType { get; set; }        // e.g. "urgency", "feature", "social_proof", "comparison", "inspirational", "educational_hook"
    public string? AgentReasoning { get; set; }  // Why the agent chose this post
    public string? AgentSessionId { get; set; }  // Groups posts from the same autonomous cycle
}
