using BlueBubbles.Core.Utils;
using Xunit;

namespace BlueBubbles.Windows.Tests;

public class UrlDetectorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("just some plain text with no link")]
    [InlineData("email me at someone@example.com")] // not a URL we link
    public void Find_ReturnsEmpty_WhenNoUrl(string? text)
    {
        Assert.Empty(UrlDetector.Find(text));
        Assert.False(UrlDetector.ContainsUrl(text));
    }

    [Theory]
    [InlineData("https://example.com")]
    [InlineData("http://example.com/path?q=1")]
    [InlineData("www.example.com")]
    public void Find_DetectsSingleUrl(string text)
    {
        var tokens = UrlDetector.Find(text);
        var token = Assert.Single(tokens);
        Assert.Equal(0, token.Start);
        Assert.Equal(text.Length, token.Length);
    }

    [Fact]
    public void Find_NormalizesBareWwwToHttps()
    {
        var token = Assert.Single(UrlDetector.Find("www.example.com"));
        Assert.Equal("www.example.com", token.Text);
        Assert.Equal("https://www.example.com", token.Url);
    }

    [Fact]
    public void Find_TrimsTrailingSentencePunctuation()
    {
        var token = Assert.Single(UrlDetector.Find("Check this out: https://example.com."));
        Assert.Equal("https://example.com", token.Text);
        Assert.Equal("https://example.com", token.Url);
    }

    [Fact]
    public void Find_KeepsBalancedTrailingParenthesis()
    {
        var token = Assert.Single(UrlDetector.Find("see https://en.wikipedia.org/wiki/Foo_(bar)"));
        Assert.Equal("https://en.wikipedia.org/wiki/Foo_(bar)", token.Text);
    }

    [Theory]
    [InlineData("https://example.com\u2026")]
    [InlineData("https://example.com\uFFFC")]
    public void Find_TrimsATrailingEllipsisOrAttachmentMarker(string text)
        => Assert.Equal("https://example.com", Assert.Single(UrlDetector.Find(text)).Url);

    [Fact]
    public void Find_EndsALinkAtAControlCharacter()
    {
        var token = Assert.Single(UrlDetector.Find("https://example.com/a\u0000b"));
        Assert.Equal("https://example.com/a", token.Url);
        Assert.Equal(token.Url.Length, token.Length);
    }

    [Fact]
    public void Find_DetectsMultipleUrlsInOrder()
    {
        var tokens = UrlDetector.Find("first https://a.com then https://b.com end");
        Assert.Equal(2, tokens.Count);
        Assert.Equal("https://a.com", tokens[0].Text);
        Assert.Equal("https://b.com", tokens[1].Text);
        Assert.True(tokens[0].Start < tokens[1].Start);
    }

    [Fact]
    public void FirstUrl_ReturnsNormalizedFirstMatch()
    {
        Assert.Equal("https://www.example.com", UrlDetector.FirstUrl("go to www.example.com now"));
        Assert.Null(UrlDetector.FirstUrl("no links here"));
    }

    [Theory]
    [InlineData("https://example.com/a", true)]
    [InlineData("HTTP://example.com", true)]
    [InlineData("ftp://example.com/a", false)]
    [InlineData("file:///C:/invented.txt", false)]
    [InlineData("mailto:someone@example.com", false)]
    [InlineData("example.com", false)]
    [InlineData(null, false)]
    [InlineData("https://example.com/a\u0000b", false)]
    [InlineData("https://example.com/a\u009Fb", false)]
    public void IsWebUrl_AcceptsOnlyHttpAndHttps(string? url, bool expected)
        => Assert.Equal(expected, UrlDetector.IsWebUrl(url));

    [Theory]
    [InlineData("see https://text.example", "https://payload.example/p", null, "https://payload.example/p")]
    [InlineData("see https://text.example", "ftp://payload.example/p", "https://original.example", "https://original.example")]
    [InlineData("see https://text.example", "file:///C:/invented.txt", null, "https://text.example")]
    [InlineData("see www.text.example", "invented-scheme:thing", "file:///C:/invented.txt", "https://www.text.example")]
    [InlineData("no link here", "file:///C:/invented.txt", "ftp://original.example", null)]
    [InlineData("see https://text.example", "https://payload.example/a\u0000b", null, "https://text.example")]
    public void CardTarget_UsesOnlyWebUrls(string text, string? url, string? originalUrl, string? expected)
        => Assert.Equal(expected, UrlDetector.CardTarget(text, url, originalUrl));

    [Theory]
    [InlineData("https://someone@real.example/path", "real.example")]
    [InlineData("https://b\u00FCcher.example/", "xn--bcher-kva.example")]
    public void DisplayHost_IsTheDestinationInAscii(string url, string expected)
        => Assert.Equal(expected, UrlDetector.DisplayHost(url));

    [Theory]
    [InlineData("https://example.com\u2026", "example.com%E2%80%A6")]
    [InlineData("https://example.com\uFFFC", "example.com%EF%BF%BC")]
    [InlineData("https://example.com\uFFFD", "example.com%EF%BF%BD")]
    [InlineData("https://example.com\u200D", "example.com%E2%80%8D")]
    [InlineData("https://exa\u200Cmple.com", "exa%E2%80%8Cmple.com")]
    [InlineData("https://\u0435xample.com\u200D", "%D0%B5xample.com%E2%80%8D")] // Cyrillic first letter
    [InlineData("https://_\u0435xample.com", "_%D0%B5xample.com")] // IdnHost returns it unencoded
    public void DisplayHost_WithoutAnAsciiForm_IsTheHostPercentEscaped(string url, string expected)
        => Assert.Equal(expected, UrlDetector.DisplayHost(url));

    [Theory]
    [InlineData("https://example.com", true)]
    [InlineData("  https://example.com  ", true)]
    [InlineData("hey https://example.com", false)]
    [InlineData("https://example.com and more", false)]
    [InlineData("https://example.com.", false)] // trailing period leaves trailing text
    [InlineData("https://example.com\u2026", true)]
    [InlineData("https://example.com\uFFFC", true)]
    public void IsSingleUrl_DistinguishesPureUrlMessages(string text, bool expected)
    {
        Assert.Equal(expected, UrlDetector.IsSingleUrl(text));
    }
}
