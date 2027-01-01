using System.Collections.Concurrent;
using BlueBubbles.Core.Configuration;
using BlueBubbles.Core.Services;

namespace BlueBubbles.Windows.Tests;

public class SocketServiceTests
{
    private sealed class FixedUrlFirebase(string url) : IFirebaseService
    {
        public Task FetchAndStoreConfigAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task<string?> FetchNewServerUrlAsync(CancellationToken ct = default) => Task.FromResult<string?>(url);
    }

    // Nothing listens on these loopback ports, so the restart that follows the refresh just fails.
    [Theory]
    [InlineData("https://127.0.0.1:1", "http://127.0.0.1:2", "https://127.0.0.1:1")]
    [InlineData("https://127.0.0.1:1", "https://127.0.0.1:2", "https://127.0.0.1:2")]
    [InlineData("http://127.0.0.1:1", "http://127.0.0.1:2", "http://127.0.0.1:2")]
    public async Task AutomaticUrlRefresh_NeverReplacesHttpsWithHttp(string current, string refreshed, string expected)
    {
        var config = new ServerConfiguration { ServerUrl = current, Password = "pw" };
        // A disconnected socket goes straight to refresh and restart, which uses none of the nulls.
        var socket = new SocketService(config, null!, new FixedUrlFirebase(refreshed), new MockSettingsService(),
            null!, null!, null!, new AppSettings());
        var log = new ConcurrentQueue<string>();
        void Capture(string entry) => log.Enqueue(entry);
        AppLog.EntryAdded += Capture;
        try
        {
            await socket.EnsureHealthyAsync().WaitAsync(TimeSpan.FromSeconds(30));

            Assert.Equal(expected, config.ServerUrl);
            if (expected == current)
            {
                Assert.Contains(log, e => e.Contains("[WARN ]") && e.Contains("HTTPS"));
                Assert.DoesNotContain(log, e => e.Contains("127.0.0.1:2"));
            }
        }
        finally
        {
            AppLog.EntryAdded -= Capture;
            socket.Disconnect();
        }
    }
}
