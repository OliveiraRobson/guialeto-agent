namespace GuialetoAgent.Application.Interfaces;

public interface IMarketingAgentService
{
    /// <summary>
    /// Full autonomous cycle: the AI brain decides strategy, then generates all posts.
    /// </summary>
    Task<List<Guid>> RunAutonomousCycleAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a single post based on a given topic/platform (manual override from UI).
    /// </summary>
    Task<Guid> GenerateMarketingPostAsync(string topic, string platform, CancellationToken cancellationToken = default);
}
