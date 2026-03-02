using GuialetoAgent.Application.Interfaces;
using GuialetoAgent.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GuialetoAgent.Infrastructure.Adapters;

public class InstagramAdapter : ISocialMediaAdapter
{
    private readonly ILogger<InstagramAdapter> _logger;
    public string PlatformName => "Instagram";

    public InstagramAdapter(ILogger<InstagramAdapter> logger)
    {
        _logger = logger;
    }

    public async Task<bool> PublishPostAsync(SocialPost post, CancellationToken cancellationToken = default)
    {
        // Mock Integration
        _logger.LogInformation("Posting to Instagram via Graph API: {Content}", post.Content);
        await Task.Delay(1000, cancellationToken); // Simulate API Call
        return true;
    }
}
