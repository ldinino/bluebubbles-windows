using BlueBubbles.Core.Data.Entities;
using BlueBubbles.Core.Models;
using BlueBubbles.Core.Utils;

namespace BlueBubbles.Windows.Tests;

/// <summary>B10: the chat-details pane and the persistence path both hang off one
/// <c>ChatUpdated</c> event and are not ordered, so the pane's cached read is stale.</summary>
public class DetailsParticipantsTests
{
    private static Handle MockHandle(string address) =>
        new(0, address, "iMessage", null, null, null, null, null, null);

    private static HandleEntity Cached(string address) =>
        new() { Id = address.GetHashCode() & 0x7fffffff, Address = address };

    [Fact]
    public void Resolve_PrefersPayloadParticipants_OverStaleCache()
    {
        var cached = new List<HandleEntity> { Cached("+15550001"), Cached("+15550002") };
        var payload = new List<Handle> { MockHandle("+15550001"), MockHandle("+15550002"), MockHandle("+15550003") };

        var resolved = DetailsParticipants.Resolve(payload, cached);

        Assert.Equal(["+15550001", "+15550002", "+15550003"], resolved.Select(h => h.Address));
    }

    [Fact]
    public void Resolve_PrefersPayloadParticipants_OnRemoval()
    {
        var cached = new List<HandleEntity> { Cached("+15550001"), Cached("+15550002"), Cached("+15550003") };
        var payload = new List<Handle> { MockHandle("+15550001"), MockHandle("+15550003") };

        var resolved = DetailsParticipants.Resolve(payload, cached);

        Assert.Equal(["+15550001", "+15550003"], resolved.Select(h => h.Address));
    }

    [Fact]
    public void Resolve_ReusesCachedEntity_ForKnownAddress()
    {
        var known = Cached("+15550001");
        var resolved = DetailsParticipants.Resolve([MockHandle("+15550001")], [known]);

        Assert.Same(known, Assert.Single(resolved));
    }

    // The fallback is load-bearing: ChatsService.ResolveParticipantsAsync documents that a
    // chat-update payload can carry no participants at all. Blanking a populated pane is worse
    // than rendering a set one beat stale.
    [Fact]
    public void Resolve_PayloadWithoutParticipants_DoesNotBlankPopulatedPane()
    {
        var cached = new List<HandleEntity> { Cached("+15550001"), Cached("+15550002") };

        Assert.Equal(["+15550001", "+15550002"],
            DetailsParticipants.Resolve(null, cached).Select(h => h.Address));
        Assert.Equal(["+15550001", "+15550002"],
            DetailsParticipants.Resolve([], cached).Select(h => h.Address));
    }

    [Fact]
    public void Resolve_NoPayloadAndNoCache_ReturnsEmpty()
    {
        Assert.Empty(DetailsParticipants.Resolve(null, null));
    }
}
