using System.Net;
using BlueBubbles.Core.Services;

namespace BlueBubbles.Windows.Tests;

// One class, so these run one at a time: they share the fixed loopback port.
public class OAuthLoopbackListenerTests
{
    private const string Origin = "http://localhost:8641";

    private static async Task<(Task<string?> Listening, string State)> StartAsync(CancellationToken ct)
    {
        var opened = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var listening = OAuthLoopbackListener.ListenForTokenAsync(state => state, ct, opened.SetResult);
        return (listening, await opened.Task.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    private static FormUrlEncodedContent Form(string token, string state) =>
        new(new Dictionary<string, string> { ["access_token"] = token, ["state"] = state });

    [Fact]
    public async Task ListenForTokenAsync_AcceptsOnlyAPostedTokenWithTheMatchingState()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var (listening, state) = await StartAsync(cts.Token);
        using var http = new HttpClient();

        // None of these is accepted, and the listener keeps waiting.
        var inQuery = await http.GetAsync($"{Origin}/oauth/complete?access_token=in-query&state={state}");
        Assert.Equal(HttpStatusCode.BadRequest, inQuery.StatusCode);
        var noState = await http.PostAsync($"{Origin}/oauth/complete", Form("no-state", ""));
        Assert.Equal(HttpStatusCode.BadRequest, noState.StatusCode);
        var otherState = await http.PostAsync($"{Origin}/oauth/complete", Form("other-state", "0000"));
        Assert.Equal(HttpStatusCode.BadRequest, otherState.StatusCode);

        var response = await http.PostAsync($"{Origin}/oauth/complete", Form("invented-token", state));

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal("invented-token", await listening);
    }

    [Fact]
    public async Task ListenForTokenAsync_UsesANewRandomStateEachTime()
    {
        var states = new List<string>();
        for (var i = 0; i < 2; i++)
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            var (listening, state) = await StartAsync(cts.Token);
            states.Add(state);
            cts.Cancel();
            Assert.Null(await listening);
        }

        Assert.All(states, s => Assert.True(s.Length >= 32));
        Assert.NotEqual(states[0], states[1]);
    }

    [Fact]
    public async Task CallbackPage_ClearsTheFragmentAndPostsTheToken()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var (listening, _) = await StartAsync(cts.Token);
        using var http = new HttpClient();

        var page = await http.GetStringAsync($"{Origin}/oauth/callback");
        cts.Cancel();
        await listening;

        Assert.Contains("history.replaceState", page);
        Assert.Contains("f.method = 'post'", page);
        Assert.DoesNotContain("access_token=", page);
    }
}
