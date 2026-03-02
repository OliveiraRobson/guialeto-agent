using GuialetoAgent.Application.Interfaces;
using GuialetoAgent.Domain.Entities;
using GuialetoAgent.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuialetoAgent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IMarketingAgentService _marketingAgent;

    public PostsController(AppDbContext dbContext, IMarketingAgentService marketingAgent)
    {
        _dbContext = dbContext;
        _marketingAgent = marketingAgent;
    }

    /// <summary>Returns all posts ordered by creation date (most recent first).</summary>
    [HttpGet]
    public async Task<IActionResult> GetAllPosts([FromQuery] string? status = null)
    {
        var query = _dbContext.SocialPosts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<PostStatus>(status, true, out var parsedStatus))
            query = query.Where(p => p.Status == parsedStatus);

        var posts = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return Ok(posts);
    }

    /// <summary>Triggers the agent to generate a single marketing post.</summary>
    [HttpPost("generate")]
    public async Task<IActionResult> GeneratePost([FromBody] GeneratePostRequest request)
    {
        var topic = string.IsNullOrWhiteSpace(request.Topic)
            ? "Por que o Guialeto é a melhor plataforma para passar no ENEM"
            : request.Topic;
        var platform = string.IsNullOrWhiteSpace(request.Platform) ? "Instagram" : request.Platform;

        var postId = await _marketingAgent.GenerateMarketingPostAsync(topic, platform);

        var post = await _dbContext.SocialPosts.FindAsync(postId);
        return Ok(post);
    }

    /// <summary>
    /// Triggers the fully autonomous cycle: agent brain decides strategy, then generates 3 posts.
    /// No human input required — the AI decides topic, platform, angle and post type.
    /// </summary>
    [HttpPost("generate/autonomous")]
    public async Task<IActionResult> RunAutonomousCycle()
    {
        var ids = await _marketingAgent.RunAutonomousCycleAsync();
        var newPosts = await _dbContext.SocialPosts
            .Where(p => ids.Contains(p.Id))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        return Ok(newPosts);
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApprovePost(Guid id, [FromServices] IEnumerable<ISocialMediaAdapter> adapters)
    {
        var post = await _dbContext.SocialPosts.FindAsync(id);
        if (post == null) return NotFound();

        var adapter = adapters.FirstOrDefault(a => string.Equals(a.PlatformName, post.TargetPlatform, StringComparison.OrdinalIgnoreCase));
        if (adapter != null)
        {
            await adapter.PublishPostAsync(post);
            post.Status = PostStatus.Published;
            post.PublishedAt = DateTime.UtcNow;
        }
        else
        {
            post.Status = PostStatus.Approved;
        }

        await _dbContext.SaveChangesAsync();
        return Ok(post);
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectPost(Guid id)
    {
        var post = await _dbContext.SocialPosts.FindAsync(id);
        if (post == null) return NotFound();

        post.Status = PostStatus.Rejected;
        await _dbContext.SaveChangesAsync();
        return Ok(post);
    }
}

public class GeneratePostRequest
{
    public string Topic { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
}
