using GuialetoAgent.Application.Interfaces;
using GuialetoAgent.Domain.Entities;
using GuialetoAgent.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace GuialetoAgent.Infrastructure.Services;

/// <summary>
/// Autonomous marketing agent that independently plans and creates content to promote Guialeto.
/// 
/// Flow:
///   1. Agent Brain (GPT-4o) analyses the current date, days until ENEM, and time of day
///   2. Brain autonomously decides WHAT to post, WHERE, and WHY — no hardcoded topics
///   3. Copywriter layer (GPT-4o) generates the actual post content and image
///   4. Posts are saved with full agent reasoning for human review before publishing
/// </summary>
public class MarketingAgentService : IMarketingAgentService
{
    private readonly IAiService _aiService;
    private readonly AppDbContext _dbContext;
    private readonly ILogger<MarketingAgentService> _logger;

    public MarketingAgentService(IAiService aiService, AppDbContext dbContext, ILogger<MarketingAgentService> logger)
    {
        _aiService = aiService;
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Full autonomous cycle:
    ///   1. Ask the AI brain to decide the best 3 posts for this exact moment
    ///   2. Generate content for each decision in parallel
    ///   3. Save everything with agent reasoning attached
    /// </summary>
    public async Task<List<Guid>> RunAutonomousCycleAsync(CancellationToken cancellationToken = default)
    {
        var sessionId = Guid.NewGuid().ToString("N")[..8]; // short ID for this planning session
        _logger.LogInformation("=== Agent Cycle [{Session}] STARTED ===", sessionId);

        // STEP 1: Agent Brain decides strategy
        var decisions = await _aiService.DecideMarketingStrategyAsync(postsCount: 3, cancellationToken);

        _logger.LogInformation("Agent Cycle [{Session}]: Brain chose {Count} posts", sessionId, decisions.Count);
        foreach (var d in decisions)
            _logger.LogInformation("  → [{Type}] {Topic} @ {Platform} | Reasoning: {Reasoning}", d.PostType, d.Topic, d.Platform, d.Reasoning);

        // STEP 2: Generate content for each decision in parallel
        var tasks = decisions.Select(decision => ExecuteDecisionAsync(decision, sessionId, cancellationToken));
        var ids = (await Task.WhenAll(tasks)).Where(id => id != Guid.Empty).ToList();

        _logger.LogInformation("=== Agent Cycle [{Session}] COMPLETE — {Count} posts created ===", sessionId, ids.Count);
        return ids;
    }

    /// <summary>
    /// Manual override: generates one post for a specific topic/platform from the UI.
    /// The AI still decides the best angle and post type autonomously.
    /// </summary>
    public async Task<Guid> GenerateMarketingPostAsync(string topic, string platform, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Manual generation: '{Topic}' for {Platform}", topic, platform);

        // Even for manual posts, we ask the AI to decide the best angle/type
        var singleDecision = new PostDecision(
            Topic: topic,
            Platform: platform,
            PostType: "feature_spotlight",
            Reasoning: "Post gerado manualmente via painel de controle.",
            Angle: "Destaque o valor único do Guialeto para este tema específico"
        );

        var id = await ExecuteDecisionAsync(singleDecision, "manual", cancellationToken);
        return id;
    }

    // ─── PRIVATE ──────────────────────────────────────────────────────────────

    private async Task<Guid> ExecuteDecisionAsync(PostDecision decision, string sessionId, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Generating content: [{Type}] '{Topic}' @ {Platform}...", decision.PostType, decision.Topic, decision.Platform);

            var (content, imageUrl) = await _aiService.GenerateSocialPostAsync(
                decision.Topic, decision.Platform, decision.PostType, decision.Angle, cancellationToken);

            var post = new SocialPost
            {
                Content        = content,
                ImageUrl       = imageUrl,
                TargetPlatform = decision.Platform,
                Status         = PostStatus.PendingApproval,
                PostType       = decision.PostType,
                AgentReasoning = decision.Reasoning,
                AgentSessionId = sessionId,
            };

            _dbContext.SocialPosts.Add(post);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Post created: {PostId} [{Type}]", post.Id, decision.PostType);
            return post.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute decision [{Type}] '{Topic}'", decision.PostType, decision.Topic);
            return Guid.Empty;
        }
    }
}
