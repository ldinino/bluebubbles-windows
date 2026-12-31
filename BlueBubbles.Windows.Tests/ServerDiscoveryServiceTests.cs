using BlueBubbles.Core.Services;

namespace BlueBubbles.Windows.Tests;

public class ServerDiscoveryServiceTests
{
    [Fact]
    public void BuildGoogleOAuthUrl_CarriesTheState()
    {
        var service = new ServerDiscoveryService(null!, new HttpClient());

        Assert.EndsWith("&state=abc123", service.BuildGoogleOAuthUrl("abc123"));
    }
}
