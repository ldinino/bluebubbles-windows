using System.Net;
using BlueBubbles.Core.Services;

namespace BlueBubbles.Windows.Tests;

public class ServerDiscoveryServiceTests
{
    private const string Projects = """
        {"results":[{"projectId":"invented-project","displayName":"Invented",
          "resources":{"realtimeDatabaseInstance":"invented-db"}}]}
        """;

    private static Task<HttpResponseMessage> Json(string json, HttpStatusCode status = HttpStatusCode.OK)
        => Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json) });

    // Answers the Google calls with one project, and pings of its server with the given status.
    private static MockHandler DiscoveryHandler(string serverUrl, HttpStatusCode pingStatus) => new(request =>
    {
        var url = request.RequestUri!.ToString();
        if (url.StartsWith("https://firebase.googleapis.com/")) return Json(Projects);
        if (url.StartsWith("https://invented-db.firebaseio.com/")) return Json($"\"{serverUrl}\"");
        return Json($"{{\"status\":{(int)pingStatus}}}", pingStatus);
    });

    [Theory]
    [InlineData(HttpStatusCode.OK, true)]
    [InlineData(HttpStatusCode.Unauthorized, true)]
    [InlineData(HttpStatusCode.TooManyRequests, true)]
    [InlineData(HttpStatusCode.NotFound, false)]
    [InlineData(HttpStatusCode.BadGateway, false)]
    public async Task DiscoverServersAsync_PingsWithoutThePassword(HttpStatusCode pingStatus, bool reachable)
    {
        var mock = DiscoveryHandler("https://invented.ngrok.example", pingStatus);
        var service = new ServerDiscoveryService(mock.CreateClient());

        var server = Assert.Single(await service.DiscoverServersAsync("invented-token"));

        Assert.Equal(reachable, server.IsReachable);
        var ping = Assert.Single(mock.Requests, r => r.RequestUri!.AbsolutePath == "/api/v1/ping");
        Assert.Equal("https://invented.ngrok.example/api/v1/ping", ping.RequestUri!.ToString());
        Assert.Null(ping.Headers.Authorization);
        Assert.True(ping.Headers.Contains("ngrok-skip-browser-warning"));
    }

    [Fact]
    public void BuildGoogleOAuthUrl_CarriesTheState()
    {
        var service = new ServerDiscoveryService(new HttpClient());

        Assert.EndsWith("&state=abc123", service.BuildGoogleOAuthUrl("abc123"));
    }
}
