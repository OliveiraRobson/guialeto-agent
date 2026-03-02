using GuialetoAgent.Domain.Entities;

namespace GuialetoAgent.Application.Interfaces;

public interface ISocialMediaAdapter
{
    string PlatformName { get; }
    Task<bool> PublishPostAsync(SocialPost post, CancellationToken cancellationToken = default);
}
