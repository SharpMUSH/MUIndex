using MUI.Catalog;
using MUI.Catalog.Persistence;
using MUI.Discovery;
using MUI.Web.Submissions;

namespace MUI.Web.Tests.Submissions;

/// <summary>What a game server submitting itself is told, apart from the store behind it.</summary>
public class SubmissionJsonEndpointTests
{
    private static GameRecord Game(DateTimeOffset? submitted, DateTimeOffset? corroborated, bool claimed = false) =>
        new(Guid.Parse("01a1dc7e-2d72-7e2a-a021-d85046aff50f"), "example-mush", "Example MUSH", null,
            LifecycleState.Active, claimed, DateTimeOffset.UnixEpoch,
            SubmittedAt: submitted, CorroboratedAt: corroborated);

    [Test]
    public async Task EachOutcomeHasItsOwnStatusCode()
    {
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.Accepted)).IsEqualTo(202);
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.AlreadyListed)).IsEqualTo(200);
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.AlreadyQueued)).IsEqualTo(200);
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.Malformed)).IsEqualTo(400);
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.TooMany)).IsEqualTo(429);
    }

    [Test]
    public async Task EveryRefusalSharesOneStatusCode()
    {
        // The form collapses the three refusals into one word so a stranger learns nothing about our
        // resolver; a status code that told them apart would undo that.
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.RefusedNotRoutable)).IsEqualTo(422);
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.Unresolvable)).IsEqualTo(422);
        await Assert.That(SubmissionJsonEndpoint.StatusOf(SubmissionOutcome.RefusedOptOut)).IsEqualTo(422);
    }

    [Test]
    public async Task ASubmissionStillWaitingForItsProbeIsNotListed()
    {
        var view = SubmissionJsonEndpoint.View(Game(DateTimeOffset.UnixEpoch, null));

        await Assert.That(view.Listed).IsFalse();
        await Assert.That(view.ClaimUrl).IsEqualTo("/g/example-mush/claim");
        await Assert.That(view.ApiUrl).IsEqualTo("/api/games/01a1dc7e-2d72-7e2a-a021-d85046aff50f");
    }

    [Test]
    public async Task ACorroboratedOrNeverSubmittedGameIsListed()
    {
        await Assert.That(SubmissionJsonEndpoint.View(Game(DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch)).Listed).IsTrue();
        await Assert.That(SubmissionJsonEndpoint.View(Game(null, null, claimed: true)).Claimed).IsTrue();
    }

    [Test]
    public async Task LookupStandingsReadAsWords()
    {
        await Assert.That(SubmissionJsonEndpoint.Word(SubmissionStanding.Listed)).IsEqualTo("listed");
        await Assert.That(SubmissionJsonEndpoint.Word(SubmissionStanding.Queued)).IsEqualTo("queued");
        await Assert.That(SubmissionJsonEndpoint.Word(SubmissionStanding.Unknown)).IsEqualTo("unknown");
    }
}
