using GuialetoAgent.Application.Interfaces;
using GuialetoAgent.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GuialetoAgent.Infrastructure.Adapters;

public class XAdapter : ISocialMediaAdapter
{
    private readonly ILogger<XAdapter> _logger;
    public string PlatformName => "X";

    public XAdapter(ILogger<XAdapter> logger)
    {
        _logger = logger;
    }

    public async Task<bool> PublishPostAsync(SocialPost post, CancellationToken cancellationToken = default)
    {
        // Mock Integration
        _logger.LogInformation("Tweeting via X API V2: {Content}", post.Content);
        await Task.Delay(500, cancellationToken); // Simulate API Call
        return true;
    }
}
