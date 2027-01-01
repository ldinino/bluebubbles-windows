using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace BlueBubbles.Core.Services;

public static class OAuthLoopbackListener
{
    private const string ListenerPrefix = "http://localhost:8641/";

    private const string FragmentExtractorHtml = """
        <!DOCTYPE html>
        <html>
        <head><title>BlueBubbles</title>
        <style>
        body { font-family: 'Segoe UI', system-ui, sans-serif; display: flex; justify-content: center;
               align-items: center; height: 100vh; margin: 0; background: #f5f5f5; color: #333; }
        .card { text-align: center; padding: 2.5rem; background: white;
                border-radius: 12px; box-shadow: 0 2px 12px rgba(0,0,0,0.08); }
        </style></head>
        <body><div class="card"><p>Completing sign-in&hellip;</p></div>
        <script>
        var p = new URLSearchParams(window.location.hash.substring(1));
        history.replaceState(null, '', window.location.pathname);
        if (p.get('access_token')) {
          var f = document.createElement('form');
          f.method = 'post';
          f.action = '/oauth/complete';
          ['access_token', 'state'].forEach(function (name) {
            var input = document.createElement('input');
            input.type = 'hidden';
            input.name = name;
            input.value = p.get(name) || '';
            f.appendChild(input);
          });
          document.body.appendChild(f);
          f.submit();
        } else {
          document.querySelector('.card').innerHTML = '<p>Could not extract token. You may close this tab.</p>';
        }
        </script>
        </body></html>
        """;

    private const string RejectedHtml = """
        <!DOCTYPE html>
        <html><head><title>BlueBubbles</title></head>
        <body><p>Sign-in couldn't be verified. Close this tab and sign in again from BlueBubbles.</p></body></html>
        """;

    private const string SuccessHtml = """
        <!DOCTYPE html>
        <html>
        <head><title>BlueBubbles</title>
        <style>
        body { font-family: 'Segoe UI', system-ui, sans-serif; display: flex; justify-content: center;
               align-items: center; height: 100vh; margin: 0; background: #f5f5f5; color: #333; }
        .card { text-align: center; padding: 2.5rem; background: white;
                border-radius: 12px; box-shadow: 0 2px 12px rgba(0,0,0,0.08); }
        .check { font-size: 3rem; }
        </style></head>
        <body><div class="card">
        <div class="check">&#x2705;</div>
        <h2>Signed in successfully</h2>
        <p>You can close this tab and return to BlueBubbles.</p>
        </div></body></html>
        """;

    /// <summary>Runs one browser sign-in: opens <paramref name="buildUrl"/> with a fresh random
    /// state and waits for the callback page to post a token back with that state. Null when
    /// cancelled.</summary>
    public static async Task<string?> ListenForTokenAsync(Func<string, string> buildUrl,
        CancellationToken ct = default, Action<string>? openBrowser = null)
    {
        var state = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        using var listener = new HttpListener();
        listener.Prefixes.Add(ListenerPrefix);
        listener.Start();
        AppLog.Info(LogCategory.OAuth, $"loopback listening on {ListenerPrefix}");

        using var _ = ct.Register(() =>
        {
            AppLog.Warn(LogCategory.OAuth, "sign-in cancelled — stopping loopback listener");
            try { listener.Stop(); } catch { }
        });

        try
        {
            var url = buildUrl(state);
            if (openBrowser is not null) openBrowser(url);
            else Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

            while (true)
            {
                HttpListenerContext context;
                try { context = await listener.GetContextAsync(); }
                catch (ObjectDisposedException) { AppLog.Warn(LogCategory.OAuth, "listener disposed before token"); return null; }
                catch (HttpListenerException) { AppLog.Warn(LogCategory.OAuth, "listener stopped before token"); return null; }

                var path = context.Request.Url?.AbsolutePath?.TrimEnd('/');
                AppLog.Info(LogCategory.OAuth, $"loopback request {path}");

                if (path == "/oauth/callback")
                {
                    await WriteHtmlAsync(context.Response, FragmentExtractorHtml);
                }
                else if (path == "/oauth/complete")
                {
                    var token = await ReadPostedTokenAsync(context.Request, state);
                    if (token is null)
                    {
                        AppLog.Warn(LogCategory.OAuth, "ignored a sign-in response that did not match this attempt");
                        await WriteHtmlAsync(context.Response, RejectedHtml, HttpStatusCode.BadRequest);
                    }
                    else
                    {
                        await WriteHtmlAsync(context.Response, SuccessHtml);
                        AppLog.Info(LogCategory.OAuth, "access token received");
                        return token;
                    }
                }
                else
                {
                    context.Response.StatusCode = 404;
                    context.Response.Close();
                }
            }
        }
        catch (OperationCanceledException) { return null; }
    }

    private static async Task<string?> ReadPostedTokenAsync(HttpListenerRequest request, string state)
    {
        if (request.HttpMethod != "POST") return null;
        using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
        var form = HttpUtility.ParseQueryString(await reader.ReadToEndAsync());
        return form["state"] == state && form["access_token"] is { Length: > 0 } token ? token : null;
    }

    private static async Task WriteHtmlAsync(HttpListenerResponse response, string html,
        HttpStatusCode status = HttpStatusCode.OK)
    {
        response.ContentType = "text/html; charset=utf-8";
        response.StatusCode = (int)status;
        var buffer = Encoding.UTF8.GetBytes(html);
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer);
        response.Close();
    }
}
