using MUI.Discovery.Tests.Support;

namespace MUI.Discovery.Tests;

/// <summary>
/// The read half of the submission surface: a game server following its own address to a listing.
/// </summary>
public class SubmissionLookupTests
{
    private static readonly CancellationToken None = CancellationToken.None;

    private static (SubmissionLookup Lookup, InMemoryCrawlTargetRepository Targets, InMemoryEndpointDirectory Endpoints) Build()
    {
        var targets = new InMemoryCrawlTargetRepository();
        var endpoints = new InMemoryEndpointDirectory();
        return (new SubmissionLookup(targets, endpoints), targets, endpoints);
    }

    [Test]
    public async Task AnAddressAGameAnswersAtNamesThatGame()
    {
        var (lookup, _, endpoints) = Build();
        var game = Guid.CreateVersion7();
        var now = DateTimeOffset.UnixEpoch;
        await endpoints.UpsertAsync(new KnownEndpoint(game, "mud.example.org", 4201, now, now), None);

        var found = await lookup.FindAsync("MUD.example.org", "4201", None);

        await Assert.That(found!.Standing).IsEqualTo(SubmissionStanding.Listed);
        await Assert.That(found.GameId).IsEqualTo(game);
    }

    [Test]
    public async Task AnAddressInTheRegistryIsQueuedAndNamesNoGame()
    {
        var (lookup, targets, _) = Build();
        var now = DateTimeOffset.UnixEpoch;
        await targets.AddAsync(new CrawlTarget
        {
            Id = Guid.CreateVersion7(),
            Host = "mud.example.org",
            Port = 4201,
            NextProbeAt = now,
            FirstSeenAt = now,
            SubmittedAt = now,
            DiscoveredVia = MUI.Catalog.DiscoverySource.Submission,
        }, None);

        var found = await lookup.FindAsync("mud.example.org:4201", null, None);

        await Assert.That(found!.Standing).IsEqualTo(SubmissionStanding.Queued);
        await Assert.That(found.GameId).IsNull();
    }

    [Test]
    public async Task AnAddressNobodyToldUsAboutIsUnknownAndCreatesNothing()
    {
        var (lookup, targets, _) = Build();

        var found = await lookup.FindAsync("mud.example.org", "4201", None);

        await Assert.That(found!.Standing).IsEqualTo(SubmissionStanding.Unknown);
        await Assert.That(targets.All.Count).IsEqualTo(0);
    }

    [Test]
    public async Task SomethingThatIsNotAnAddressIsNotLookedUp()
    {
        var (lookup, _, _) = Build();

        await Assert.That(await lookup.FindAsync("mud.example.org", null, None)).IsNull();
        await Assert.That(await lookup.FindAsync(" ", "4201", None)).IsNull();
    }
}
