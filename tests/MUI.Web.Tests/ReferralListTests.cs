using System.Text.RegularExpressions;

using MUI.Catalog;
using MUI.Web.Components.Pages;
using MUI.Web.Fixtures;

namespace MUI.Web.Tests;

/// <summary>
/// The game page's referral list, as markup rather than as words.
/// </summary>
/// <remarks>
/// <see cref="Render.Text"/> turns every tag into a space, so it cannot see the bug this guards:
/// whitespace-only text beside a Razor code block is dropped by the compiler, and a neighbour's name
/// rendered flush against "since 18 Dec 2026" — <c>SharpMUSH Communitysince 18 Dec 2026</c> to a
/// reader, a copy-paste and a screen reader alike.
/// </remarks>
public class ReferralListTests
{
    private static readonly DateTimeOffset Now = new(2026, 7, 30, 20, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task APresentNeighboursNameIsSeparatedFromItsDate()
    {
        var item = await NeighbourItem(present: true);

        await Assert.That(Regex.IsMatch(item, @"</a>\s+<span")).IsTrue();
    }

    [Test]
    public async Task ADroppedNeighboursNameIsSeparatedFromItsNote()
    {
        var item = await NeighbourItem(present: false);

        await Assert.That(Regex.IsMatch(item, @"</a>\s+<span")).IsTrue();
    }

    private static async Task<string> NeighbourItem(bool present)
    {
        var html = await Render.PageAsync<Game>(
            new() { ["Slug"] = "m-u-s-h" },
            query: string.Empty,
            queries: new WithNeighbour(present));

        var start = html.IndexOf("<ul class=\"neighbours\">", StringComparison.Ordinal);
        await Assert.That(start).IsGreaterThanOrEqualTo(0);
        var end = html.IndexOf("</ul>", start, StringComparison.Ordinal);

        return html[start..end];
    }

    /// <summary>
    /// Wraps the demo fixture rather than editing it, so no reader of the demo site sees a referral
    /// that game never published.
    /// </summary>
    private sealed class WithNeighbour(bool present) : IGameQueries
    {
        private readonly FixtureGameQueries _inner = new();

        public Task<GameListing> SearchAsync(GameFilter filter, CancellationToken cancellationToken = default) =>
            _inner.SearchAsync(filter, cancellationToken);

        public Task<IReadOnlyList<GameSummary>> ListAsync(
            GameFilter filter, CancellationToken cancellationToken = default) =>
            _inner.ListAsync(filter, cancellationToken);

        public async Task<GamePage?> FindAsync(string slug, CancellationToken cancellationToken = default) =>
            With(await _inner.FindAsync(slug, cancellationToken));

        public async Task<GamePage?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
            With(await _inner.FindAsync(id, cancellationToken));

        public Task<GameSummary?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _inner.FindByIdAsync(id, cancellationToken);

        public Task<LivenessFeeds> FeedsAsync(CancellationToken cancellationToken = default) =>
            _inner.FeedsAsync(cancellationToken);

        public Task<EcosystemDashboard> EcosystemAsync(CancellationToken cancellationToken = default) =>
            _inner.EcosystemAsync(cancellationToken);

        public Task<Rankings> RankingsAsync(
            RankingSpan span = RankingSpan.Week, CancellationToken cancellationToken = default) =>
            _inner.RankingsAsync(span, cancellationToken);

        public Task<IReadOnlyList<RecentGameChange>> RecentFieldChangesAsync(
            int limit, int perGameLimit = 3, CancellationToken cancellationToken = default) =>
            _inner.RecentFieldChangesAsync(limit, perGameLimit, cancellationToken);

        private GamePage? With(GamePage? page) =>
            page is null
                ? page
                : page with
                {
                    Neighbours =
                    [
                        new ReferralNeighbour(
                            "sharpmush-community", "SharpMUSH Community", "sharpmush.example", 4201,
                            ReferralDirection.Lists, Now.AddDays(-3), Now.AddHours(-1), present),
                    ],
                };
    }
}
