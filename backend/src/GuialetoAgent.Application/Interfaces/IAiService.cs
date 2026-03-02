using GuialetoAgent.Domain.Entities;

namespace GuialetoAgent.Application.Interfaces;

public interface IAiService
{
    /// <summary>
    /// AI agent brain: autonomously decides what marketing posts to create right now.
    /// Returns a list of strategic decisions with reasoning.
    /// </summary>
    Task<List<PostDecision>> DecideMarketingStrategyAsync(int postsCount = 3, CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates the actual post content and image based on a strategic decision.
    /// </summary>
    Task<(string Content, string? ImageUrl)> GenerateSocialPostAsync(string topic, string platform, string postType = "general", string angle = "", CancellationToken cancellationToken = default);

    Task<string> GenerateReplyAsync(string leadMessage, string context, CancellationToken cancellationToken = default);
}
