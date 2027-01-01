using System.Net;
using System.Text.Json;
using BlueBubbles.Core.Configuration;
using BlueBubbles.Core.Models;
using BlueBubbles.Core.Services;

namespace BlueBubbles.Windows.Tests;

public class LocalhostDetectionServiceTests
{
    private static readonly string ServerInfoWithIps = """
        {"status":200,"message":"OK","data":{"os_version":"14.0","server_version":"1.9.0","private_api":true,"helper_connected":true,"proxy_service":"ngrok","detected_icloud":null,"local_ipv4s":["192.168.1.50","192.168.1.51"],"local_ipv6s":["fd00::1"],"platform":"darwin"}}
        """;

    private static readonly string PingResponse = """{"status":200,"message":"pong"}""";

    private static (LocalhostDetectionService service, AppSettings settings, BlueBubblesApiService api) CreateService(
        Func<HttpRequestMessage, Task<HttpResponseMessage>> handler,
        string serverUrl = "https://remote.example.com",
        params (string Address, int PrefixLength)[] localSubnets)
    {
        var mock = new MockHandler(handler);
        var config = new ServerConfiguration { ServerUrl = serverUrl, Password = "pw" };
        var settings = new AppSettings { LocalhostPort = "1234" };
        var api = new BlueBubblesApiService(new HttpClient(mock), config, settings);
        if (localSubnets.Length == 0)
            localSubnets = [("192.168.1.10", 24), ("fd00::10", 64)];
        var service = new LocalhostDetectionService(api, settings,
            () => localSubnets.Select(s => (IPAddress.Parse(s.Address), s.PrefixLength)));
        return (service, settings, api);
    }

    [Fact]
    public async Task TryActivateAsync_NoPort_ReturnsFalse()
    {
        var (service, settings, api) = CreateService(_ =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        settings.LocalhostPort = string.Empty;

        var result = await service.TryActivateAsync();

        Assert.False(result);
        Assert.Null(service.ResolvedLocalUrl);
        Assert.Null(api.OriginOverride);
    }

    [Fact]
    public async Task TryActivateAsync_ServerInfoFails_ReturnsFalse()
    {
        var (service, _, api) = CreateService(_ =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("""{"status":500,"message":"error"}""")
            }));

        var result = await service.TryActivateAsync();

        Assert.False(result);
        Assert.Null(service.ResolvedLocalUrl);
        Assert.Null(api.OriginOverride);
    }

    [Fact]
    public async Task TryActivateAsync_Ipv4Reachable_SetsOverride()
    {
        var (service, _, api) = CreateService(req =>
        {
            var url = req.RequestUri!.ToString();
            if (url.Contains("server/info"))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ServerInfoWithIps)
                });
            if (url.Contains("192.168.1.50:1234"))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(PingResponse)
                });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        });

        var result = await service.TryActivateAsync();

        Assert.True(result);
        Assert.Equal("https://192.168.1.50:1234", service.ResolvedLocalUrl);
        Assert.Equal("https://192.168.1.50:1234", api.OriginOverride);
    }

    [Fact]
    public async Task TryActivateAsync_HttpsFails_FallsBackToHttp()
    {
        var (service, _, api) = CreateService(req =>
        {
            var url = req.RequestUri!.ToString();
            if (url.Contains("server/info"))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ServerInfoWithIps)
                });
            if (url.StartsWith("http://192.168.1.50:1234"))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(PingResponse)
                });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        });

        var result = await service.TryActivateAsync();

        Assert.True(result);
        Assert.Equal("http://192.168.1.50:1234", service.ResolvedLocalUrl);
        Assert.Equal("http://192.168.1.50:1234", api.OriginOverride);
    }

    [Fact]
    public async Task TryActivateAsync_AllPingsFail_ReturnsFlase()
    {
        var (service, _, api) = CreateService(req =>
        {
            var url = req.RequestUri!.ToString();
            if (url.Contains("server/info"))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ServerInfoWithIps)
                });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        });

        var result = await service.TryActivateAsync();

        Assert.False(result);
        Assert.Null(service.ResolvedLocalUrl);
        Assert.Null(api.OriginOverride);
    }

    [Fact]
    public async Task TryActivateAsync_Ipv6Preferred_WhenEnabled()
    {
        var (service, settings, api) = CreateService(req =>
        {
            var url = req.RequestUri!.ToString();
            if (url.Contains("server/info"))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ServerInfoWithIps)
                });
            if (url.Contains("[fd00::1]:1234"))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(PingResponse)
                });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        });
        settings.UseLocalIpv6 = true;

        var result = await service.TryActivateAsync();

        Assert.True(result);
        Assert.Contains("[fd00::1]:1234", service.ResolvedLocalUrl!);
    }

    [Fact]
    public void Deactivate_ClearsState()
    {
        var (service, _, api) = CreateService(_ =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));

        api.OriginOverride = "https://192.168.1.50:1234";

        service.Deactivate();

        Assert.Null(service.ResolvedLocalUrl);
        Assert.Null(api.OriginOverride);
    }

    private static Task<HttpResponseMessage> Respond(string json)
        => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });

    private static Task<HttpResponseMessage> Unavailable()
        => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

    private static string ServerInfo(params string[] addresses) => JsonSerializer.Serialize(new
    {
        status = 200,
        message = "OK",
        data = new
        {
            local_ipv4s = addresses.Where(a => !a.Contains(':')).ToArray(),
            local_ipv6s = addresses.Where(a => a.Contains(':')).ToArray()
        }
    });

    [Fact]
    public async Task TryActivateAsync_SetsOverrideOnlyOnceAnAddressPasses()
    {
        BlueBubblesApiService? api = null;
        var duringPings = new List<string?>();
        var (service, _, created) = CreateService(req =>
        {
            var url = req.RequestUri!.ToString();
            if (url.Contains("server/info")) return Respond(ServerInfoWithIps);
            duringPings.Add(api!.OriginOverride);
            return url.Contains("192.168.1.51:1234") ? Respond(PingResponse) : Unavailable();
        });
        api = created;

        Assert.True(await service.TryActivateAsync());

        Assert.NotEmpty(duringPings);
        Assert.All(duringPings, Assert.Null);
        Assert.Equal("https://192.168.1.51:1234", api.OriginOverride);
    }

    [Fact]
    public async Task Deactivate_DuringAProbe_LeavesTheOverrideDropped()
    {
        var pinging = new TaskCompletionSource();
        var release = new TaskCompletionSource();
        var (service, _, api) = CreateService(async req =>
        {
            if (req.RequestUri!.ToString().Contains("server/info")) return await Respond(ServerInfoWithIps);
            pinging.TrySetResult();
            await release.Task;
            return await Respond(PingResponse);
        });

        var probe = service.TryActivateAsync();
        await pinging.Task.WaitAsync(TimeSpan.FromSeconds(5));
        service.Deactivate();
        release.SetResult();

        Assert.False(await probe);
        Assert.Null(api.OriginOverride);
        Assert.Null(service.ResolvedLocalUrl);
    }

    [Fact]
    public async Task Deactivate_DuringAPing_SendsNoFurtherPings()
    {
        LocalhostDetectionService? service = null;
        var pings = 0;
        var (created, settings, _) = CreateService(req =>
        {
            if (req.RequestUri!.ToString().Contains("server/info")) return Respond(ServerInfoWithIps);
            pings++;
            service!.Deactivate();
            return Unavailable();
        });
        service = created;
        settings.UseLocalIpv6 = true;

        Assert.False(await service.TryActivateAsync());

        Assert.Equal(1, pings);
    }

    [Fact]
    public async Task TryActivateAsync_AfterADrop_ProbesAgainEvenWhileAnOlderProbeRuns()
    {
        var pinging = new TaskCompletionSource();
        var release = new TaskCompletionSource();
        var (service, _, api) = CreateService(async req =>
        {
            if (req.RequestUri!.ToString().Contains("server/info")) return await Respond(ServerInfoWithIps);
            pinging.TrySetResult();
            await release.Task;
            return await Respond(PingResponse);
        });

        var older = service.TryActivateAsync();
        await pinging.Task.WaitAsync(TimeSpan.FromSeconds(5));
        service.Deactivate();
        var newer = service.TryActivateAsync();
        release.SetResult();

        Assert.False(await older);
        Assert.True(await newer);
        Assert.Equal("https://192.168.1.50:1234", api.OriginOverride);
    }

    [Fact]
    public async Task TryActivateAsync_AddressOnNoLocalSubnet_IsNotProbed()
    {
        var pinged = new List<string>();
        var (service, _, api) = CreateService(req =>
        {
            if (req.RequestUri!.ToString().Contains("server/info")) return Respond(ServerInfo("203.0.113.50"));
            pinged.Add(req.RequestUri.Host);
            return Respond(PingResponse);
        });

        Assert.False(await service.TryActivateAsync());

        Assert.Empty(pinged);
        Assert.Null(api.OriginOverride);
    }

    [Theory]
    [InlineData("192.168.1.10", 24, "192.168.1.200", true)]
    [InlineData("192.168.1.10", 24, "192.168.2.200", false)]
    [InlineData("10.1.16.5", 20, "10.1.31.9", true)]
    [InlineData("10.1.16.5", 20, "10.1.32.9", false)]
    [InlineData("2001:db8:1::10", 64, "2001:db8:1::99", true)]
    [InlineData("2001:db8:1::10", 64, "2001:db8:2::99", false)]
    [InlineData("192.168.1.10", 24, "fd00::1", false)]
    [InlineData("fe80::10", 64, "fe80::1", false)]
    [InlineData("192.168.1.10", 0, "203.0.113.9", false)]
    [InlineData("192.168.1.10", 24, "host.example", false)]
    [InlineData("169.254.10.10", 16, "169.254.20.20", false)]
    public async Task TryActivateAsync_ProbesOnlyAddressesOnALocalSubnet(
        string local, int prefixLength, string reported, bool probed)
    {
        var pings = 0;
        var (service, settings, _) = CreateService(req =>
        {
            if (req.RequestUri!.ToString().Contains("server/info")) return Respond(ServerInfo(reported));
            pings++;
            return Respond(PingResponse);
        }, localSubnets: (local, prefixLength));
        settings.UseLocalIpv6 = true;

        Assert.Equal(probed, await service.TryActivateAsync());
        Assert.Equal(probed, pings > 0);
    }

    [Fact]
    public async Task TryActivateAsync_ConcurrentCalls_DoesNotCrash()
    {
        var (service, _, _) = CreateService(async req =>
        {
            var url = req.RequestUri!.ToString();
            if (url.Contains("server/info"))
            {
                await Task.Delay(50);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ServerInfoWithIps)
                };
            }
            if (url.Contains("192.168.1.50:1234"))
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(PingResponse)
                };
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        });

        var tasks = Enumerable.Range(0, 5)
            .Select(_ => service.TryActivateAsync())
            .ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Contains(true, results);
    }
}
