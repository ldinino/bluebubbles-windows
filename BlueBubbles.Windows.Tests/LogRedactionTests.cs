using System.Collections.Concurrent;
using System.Net;
using BlueBubbles.Core.Configuration;
using BlueBubbles.Core.Services;

namespace BlueBubbles.Windows.Tests;

public class LogRedactionTests
{
    private static readonly ConcurrentQueue<string> Lines = new();

    static LogRedactionTests() => AppLog.EntryAdded += Lines.Enqueue;

    private static string Logged(string message)
    {
        var marker = Guid.NewGuid().ToString("N");
        AppLog.Info(LogCategory.App, $"{message} [{marker}]");
        return Lines.Single(line => line.Contains(marker));
    }

    [Theory]
    [InlineData("GET https://host.example/ping?guid=s3cret%21 failed", "https://host.example/ping?guid=*** failed")]
    [InlineData("https://host.example/x?a=1&password=s3cret&b=2", "x?a=1&password=***&b=2")]
    [InlineData("https://host.example/x?access_token=s3cret", "x?access_token=***")]
    [InlineData("https://host.example/x?auth=s3cret", "x?auth=***")]
    [InlineData("https://host.example/x?KEY=s3cret", "x?KEY=***")]
    public void LogLine_RedactsCredentialQueryValues(string message, string expected)
    {
        var line = Logged(message);

        Assert.Contains(expected, line);
        Assert.DoesNotContain("s3cret", line);
    }

    [Theory]
    [InlineData("Attach download done guid=att-123 name='photo.jpg'")]
    [InlineData("https://host.example/x?monkey=banana&passwords=2")]
    public void LogLine_LeavesOtherTextAlone(string message)
        => Assert.Contains(message, Logged(message));

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, """{"error":"body-marker-refused"}""", "body-marker-refused")]
    [InlineData(HttpStatusCode.OK, """{"fields":{"x":{"stringValue":"body-marker-document"}}}""", "body-marker-document")]
    public async Task FirestoreLookup_DoesNotLogTheResponse(HttpStatusCode status, string body, string marker)
    {
        var handler = new MockHandler(request => Task.FromResult(
            request.RequestUri!.Host == "firestore.googleapis.com"
                ? new HttpResponseMessage(status) { Content = new StringContent(body) }
                : new HttpResponseMessage(HttpStatusCode.BadRequest)));
        var config = new ServerConfiguration
        {
            FcmProjectId = "invented-project", FcmApiKey = "invented-key", FcmApplicationId = "invented-app"
        };
        var firebase = new FirebaseService(new MockApiService(), config, handler.CreateClient());

        Assert.Null(await firebase.FetchNewServerUrlAsync());

        Assert.Contains(Lines, line => line.Contains("Firestore"));
        Assert.DoesNotContain(Lines, line => line.Contains(marker));
    }
}
