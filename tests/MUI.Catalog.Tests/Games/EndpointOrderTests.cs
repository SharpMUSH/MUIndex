using MUI.Catalog;

namespace MUI.Catalog.Tests;

/// <summary>
/// The order a game page lists its addresses in: the declared hostname, other names, then IP
/// literals. Measured on <c>sharpmush-community</c>, which led with an Intermud-3 router's
/// <c>82.197.66.125 4201</c> above the <c>telnet.sharpmush.com 4201</c> its MSSP names.
/// </summary>
public class EndpointOrderTests
{
    private static readonly DateTimeOffset Seen = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    private static GameEndpointView At(string host, int port, string kind = "telnet") =>
        new(host, port, kind, TlsMeasured: false, Seen, Seen, "active");

    [Test]
    public async Task TheDeclaredHostnameComesFirstThenNamesThenAddresses()
    {
        var sorted = EndpointOrder.Sort(
            [
                At("82.197.66.125", 4201),
                At("mush.sharpmush.com", 443, "websocket"),
                At("telnet.sharpmush.com", 4201),
            ],
            "telnet.sharpmush.com");

        await Assert.That(string.Join(' ', sorted.Select(e => e.Host)))
            .IsEqualTo("telnet.sharpmush.com mush.sharpmush.com 82.197.66.125");
    }

    [Test]
    public async Task WithNoDeclaredHostnameNamesStillLeadAddresses()
    {
        var sorted = EndpointOrder.Sort(
            [At("2001:db8::1", 4000), At("10.0.0.5", 4000), At("zeta.example.org", 4000)],
            declaredHostname: null);

        await Assert.That(sorted[0].Host).IsEqualTo("zeta.example.org");
    }

    /// <summary>The declared value is compared as a host is stored: case and a trailing dot aside.</summary>
    [Test]
    public async Task TheDeclaredHostnameIsMatchedAsAHostIsStored()
    {
        var sorted = EndpointOrder.Sort(
            [At("a.example.org", 4000), At("play.example.org", 4000)],
            "Play.Example.Org.");

        await Assert.That(sorted[0].Host).IsEqualTo("play.example.org");
    }

    /// <summary>A declared HOSTNAME may name an IP; it still leads, since it is what the game asked for.</summary>
    [Test]
    public async Task ADeclaredAddressLiteralStillLeads()
    {
        var sorted = EndpointOrder.Sort(
            [At("play.example.org", 4000), At("203.0.113.7", 4000)],
            "203.0.113.7");

        await Assert.That(sorted[0].Host).IsEqualTo("203.0.113.7");
    }

    /// <summary>One host's ports stay in port order within its rank.</summary>
    [Test]
    public async Task PortsOfOneHostStayInPortOrder()
    {
        var sorted = EndpointOrder.Sort(
            [At("play.example.org", 4001), At("play.example.org", 4000)],
            "play.example.org");

        await Assert.That(string.Join(' ', sorted.Select(e => e.Port))).IsEqualTo("4000 4001");
    }

    [Test]
    [Arguments("82.197.66.125", true)]
    [Arguments("2001:db8::1", true)]
    [Arguments("[2001:db8::1]", true)]
    [Arguments("4000", false)]
    [Arguments("telnet.sharpmush.com", false)]
    [Arguments("1.example.org", false)]
    public async Task AnAddressLiteralIsAnIpWithADotOrAColon(string host, bool literal) =>
        await Assert.That(EndpointOrder.IsAddressLiteral(host)).IsEqualTo(literal);
}
