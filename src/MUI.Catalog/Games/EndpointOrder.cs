using System.Net;

using MUI.Catalog.Persistence;

namespace MUI.Catalog;

/// <summary>
/// The order a game's addresses are shown in: the hostname the game declares first, then other
/// names, then IP literals.
/// </summary>
/// <remarks>
/// <para>
/// A game reached at a name and at the address that name resolves to has two endpoint rows, both
/// measured: <c>IdentityMatcher</c> attaches a bare-IP probe to the game whose named endpoint
/// resolves to it, and the IP usually arrives from Intermud-3, where the router records the address
/// a mud connected from rather than any name. Sorted by host alone, a digit sorts before a letter, so
/// <c>sharpmush-community</c> led with <c>82.197.66.125 4201</c> above the
/// <c>telnet.sharpmush.com 4201</c> it had answered at for weeks.
/// </para>
/// <para>
/// Ordering only. The IP stays listed, because the game answered there and §7.5 deletes nothing;
/// what changes is which address a reader, a <c>telnet://</c> link in the structured data and the
/// preview card meet first. A name is preferred because it survives the game moving machines, and the
/// declared <c>HOSTNAME</c> above other names because it is the one the game asked to be reached at.
/// </para>
/// </remarks>
public static class EndpointOrder
{
    public static IReadOnlyList<GameEndpointView> Sort(
        IEnumerable<GameEndpointView> endpoints,
        string? declaredHostname)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var declared = string.IsNullOrWhiteSpace(declaredHostname)
            ? null
            : HostName.Normalize(declaredHostname);

        return [.. endpoints
            .OrderBy(e => Rank(e.Host, declared))
            .ThenBy(e => e.Host, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.Port)];
    }

    private static int Rank(string host, string? declared)
    {
        if (declared is not null && string.Equals(HostName.Normalize(host), declared, StringComparison.Ordinal))
        {
            return 0;
        }

        return IsAddressLiteral(host) ? 2 : 1;
    }

    /// <summary>
    /// An IPv4 or IPv6 literal. <see cref="IPAddress.TryParse(string?, out IPAddress?)"/> alone also
    /// accepts a bare integer such as <c>4000</c>, so a literal must carry a dot or a colon too.
    /// </summary>
    public static bool IsAddressLiteral(string host)
    {
        var bare = host.Trim().Trim('[', ']');

        return (bare.Contains('.', StringComparison.Ordinal) || bare.Contains(':', StringComparison.Ordinal))
            && IPAddress.TryParse(bare, out _);
    }
}
