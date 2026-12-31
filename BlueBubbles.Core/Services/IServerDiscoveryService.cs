using BlueBubbles.Core.Models;

namespace BlueBubbles.Core.Services;

public interface IServerDiscoveryService
{
    string BuildGoogleOAuthUrl(string state);
    Task<List<DiscoveredServer>> DiscoverServersAsync(string accessToken, CancellationToken ct = default);
}
