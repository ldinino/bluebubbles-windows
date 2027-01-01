using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using BlueBubbles.Core.Configuration;

namespace BlueBubbles.Core.Services;

public class LocalhostDetectionService : ILocalhostDetectionService
{
    private readonly IBlueBubblesApiService _api;
    private readonly AppSettings _appSettings;
    private readonly Func<IEnumerable<(IPAddress Address, int PrefixLength)>> _localAddresses;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly object _overrideLock = new();
    // Bumped by Deactivate, so a probe requested before it cannot set the override again.
    private int _generation;
    private static readonly TimeSpan PingTimeout = TimeSpan.FromSeconds(3);

    public string? ResolvedLocalUrl { get; private set; }

    public LocalhostDetectionService(IBlueBubblesApiService api, AppSettings appSettings,
        Func<IEnumerable<(IPAddress Address, int PrefixLength)>>? localAddresses = null)
    {
        _api = api;
        _appSettings = appSettings;
        _localAddresses = localAddresses ?? ActiveAdapterAddresses;
    }

    public async Task<bool> TryActivateAsync(CancellationToken ct = default)
    {
        var port = _appSettings.LocalhostPort;
        if (string.IsNullOrEmpty(port))
        {
            Deactivate();
            return false;
        }

        var generation = Volatile.Read(ref _generation);
        await _lock.WaitAsync(ct);
        try
        {
            // Server info must come from the configured URL, not from an earlier LAN address.
            var previous = ResolvedLocalUrl;
            if (!TryApply(generation, null)) return false;

            List<string> ipv4s;
            List<string> ipv6s;
            try
            {
                var info = await _api.GetServerInfoAsync(ct);
                if (info.Status != 200 || info.Data is null)
                {
                    TryApply(generation, previous);
                    return false;
                }
                ipv4s = info.Data.LocalIpv4s ?? [];
                ipv6s = info.Data.LocalIpv6s ?? [];
            }
            catch
            {
                TryApply(generation, previous);
                return false;
            }

            var local = LocalAddresses();
            string? found = null;

            if (_appSettings.UseLocalIpv6 && ipv6s.Count > 0)
                found = await ProbeAddressesAsync(ipv6s, local, port, generation, ct);

            if (found is null && ipv4s.Count > 0)
                found = await ProbeAddressesAsync(ipv4s, local, port, generation, ct);

            if (!TryApply(generation, found) || found is null)
                return false;

            AppLog.Info(LogCategory.Socket, $"Local connection active: {found}");
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    public void Deactivate()
    {
        lock (_overrideLock)
        {
            _generation++;
            ResolvedLocalUrl = null;
            _api.OriginOverride = null;
        }
    }

    // False when the override was dropped after this probe was requested.
    private bool TryApply(int generation, string? url)
    {
        lock (_overrideLock)
        {
            if (generation != _generation) return false;
            ResolvedLocalUrl = url;
            _api.OriginOverride = url;
            return true;
        }
    }

    private async Task<string?> ProbeAddressesAsync(
        List<string> ips, List<(IPAddress Address, int PrefixLength)> local, string port, int generation,
        CancellationToken ct)
    {
        string[] schemes = ["https", "http"];

        foreach (var ip in ips)
        {
            // Only addresses on a network this PC is on are probed; otherwise the server URL is used.
            // Link-local prefixes are the same on every network, so a match there proves nothing.
            if (!IPAddress.TryParse(ip, out var address)
                || IsLinkLocal(address)
                || !local.Any(l => SameSubnet(address, l.Address, l.PrefixLength)))
                continue;

            var host = address.AddressFamily == AddressFamily.InterNetworkV6 ? $"[{address}]" : address.ToString();

            foreach (var scheme in schemes)
            {
                ct.ThrowIfCancellationRequested();
                // Deactivate makes this probe stale: start nothing more.
                if (generation != Volatile.Read(ref _generation)) return null;

                var candidate = $"{scheme}://{host}:{port}";

                if (await PingAddressAsync(candidate, ct))
                    return candidate;
            }
        }
        return null;
    }

    private async Task<bool> PingAddressAsync(string address, CancellationToken ct)
    {
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(PingTimeout);
            var response = await _api.PingAddressAsync(address, cts.Token);
            return response.Status == 200;
        }
        catch
        {
            return false;
        }
    }

    private List<(IPAddress Address, int PrefixLength)> LocalAddresses()
    {
        try { return _localAddresses().ToList(); }
        catch (NetworkInformationException ex)
        {
            AppLog.Warn(LogCategory.Socket, $"Could not read the network adapters: {ex.Message}");
            return [];
        }
    }

    private static IEnumerable<(IPAddress Address, int PrefixLength)> ActiveAdapterAddresses()
        => NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up
                        && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Select(a => (a.Address, a.PrefixLength));

    // 169.254.0.0/16 and fe80::/10.
    private static bool IsLinkLocal(IPAddress address)
        => address.IsIPv6LinkLocal || address.GetAddressBytes() is [169, 254, _, _];

    private static bool SameSubnet(IPAddress candidate, IPAddress local, int prefixLength)
    {
        var a = candidate.GetAddressBytes();
        var b = local.GetAddressBytes();
        // Different lengths means different address families.
        if (a.Length != b.Length || prefixLength <= 0 || prefixLength > a.Length * 8) return false;

        for (var bit = 0; bit < prefixLength; bit += 8)
        {
            var mask = 0xFF << Math.Max(0, 8 - (prefixLength - bit));
            if (((a[bit / 8] ^ b[bit / 8]) & mask & 0xFF) != 0) return false;
        }
        return true;
    }
}
