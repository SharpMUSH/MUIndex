using System.Text.Json;

using MUI.Catalog.Persistence;
using MUI.Discovery;
using MUI.Web.Api;
using MUI.Web.Components;

namespace MUI.Web.Submissions;

/// <summary>What a game server sends to submit its own address.</summary>
/// <param name="Host">A host name, or <c>host:port</c> with <paramref name="Port"/> left out.</param>
/// <param name="Port">The telnet port.</param>
public sealed record SubmissionRequest(string? Host, int? Port);

/// <summary>The game an address belongs to, with the links a server needs to send its admin onward.</summary>
/// <param name="Listed">
/// False while a submitted game waits for a probe to show a MU* there (§7.8): it has an id and a
/// page but is not in the listing yet.
/// </param>
public sealed record SubmittedGameView(
    Guid Id,
    string Slug,
    string Name,
    bool Listed,
    bool Claimed,
    string Url,
    string ApiUrl,
    string ClaimUrl);

/// <summary>The one JSON shape both verbs answer with.</summary>
/// <param name="Result">
/// The same words the form's result page uses (<see cref="SubmitLinks.Token"/>), plus
/// <c>listed</c>, <c>queued</c> and <c>unknown</c> from a lookup. Refusals collapse to
/// <c>undialable</c> exactly as the form's do.
/// </param>
public sealed record SubmissionView(string Result, string? Host, int? Port, SubmittedGameView? Game);

/// <summary>
/// The submission form for programs: a game server submitting itself, and following the address
/// to its listing afterwards.
/// </summary>
/// <remarks>
/// <b>Not the read API.</b> <c>/api</c> writes nothing and its guard tests say so; this is the form's
/// own write, beside it at <c>/submit.json</c>, through the same <see cref="SubmissionService"/> and
/// the same per-source bound. A server that asks again and again is a source like any other.
/// <para>
/// <b>The GET spends nothing.</b> It reads what a second submission would be told, through
/// <see cref="SubmissionLookup"/>, so a server can poll its own address without using up its bound.
/// </para>
/// No antiforgery: a JSON body is not something a third-party page can make a browser send to us
/// cross-site without a CORS preflight, and this route answers no preflight. A body that does not say
/// it is JSON (a cross-site form can send <c>text/plain</c>) is refused before it reaches
/// <see cref="SubmissionService"/>, so it spends nothing of anyone's bound.
/// <para>
/// <b>The GET is never cached.</b> A queued answer must not outlive the listing it turns into.
/// </para>
/// </remarks>
public static class SubmissionJsonEndpoint
{
    public const string Path = "/submit.json";

    public static void MapMuiSubmissionJson(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.MapPost(Path, async (
            HttpContext context,
            SubmissionService submissions,
            SubmissionSource sources,
            IGameStore games) =>
        {
            if (!context.Request.HasJsonContentType())
            {
                return Results.Json(
                    new SubmissionView(SubmitLinks.Token(SubmissionOutcome.Malformed), null, null, null),
                    ApiJson.Options,
                    statusCode: StatusCodes.Status400BadRequest);
            }

            var request = await ReadAsync(context);
            var receipt = await submissions.SubmitAsync(
                request?.Host,
                request?.Port?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                await sources.OfAsync(SubmitterAddress.Of(context), context.RequestAborted),
                context.RequestAborted);

            var game = receipt.GameId is { } id ? await games.ByIdAsync(id, context.RequestAborted) : null;

            return Results.Json(
                new SubmissionView(
                    SubmitLinks.Token(receipt.Outcome),
                    receipt.Address?.Host,
                    receipt.Address?.Port,
                    game is null ? null : View(game)),
                ApiJson.Options,
                statusCode: StatusOf(receipt.Outcome));
        }).DisableAntiforgery();

        app.MapGet(Path, async (
            HttpContext context,
            SubmissionLookup lookup,
            IGameStore games,
            string? host,
            string? port) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            var found = await lookup.FindAsync(host, port, context.RequestAborted);
            if (found is null)
            {
                return Results.Json(
                    new SubmissionView(SubmitLinks.Token(SubmissionOutcome.Malformed), null, null, null),
                    ApiJson.Options,
                    statusCode: StatusCodes.Status400BadRequest);
            }

            var game = found.GameId is { } id ? await games.ByIdAsync(id, context.RequestAborted) : null;

            return Results.Json(
                new SubmissionView(Word(found.Standing), found.Address.Host, found.Address.Port,
                    game is null ? null : View(game)),
                ApiJson.Options,
                statusCode: found.Standing is SubmissionStanding.Unknown
                    ? StatusCodes.Status404NotFound
                    : StatusCodes.Status200OK);
        });
    }

    /// <summary>Accepted gets 202, since the work is queued; a refusal says which kind with its code.</summary>
    public static int StatusOf(SubmissionOutcome outcome) => outcome switch
    {
        SubmissionOutcome.Accepted => StatusCodes.Status202Accepted,
        SubmissionOutcome.AlreadyListed or SubmissionOutcome.AlreadyQueued => StatusCodes.Status200OK,
        SubmissionOutcome.Malformed => StatusCodes.Status400BadRequest,
        SubmissionOutcome.TooMany => StatusCodes.Status429TooManyRequests,
        _ => StatusCodes.Status422UnprocessableEntity,
    };

    public static string Word(SubmissionStanding standing) => standing switch
    {
        SubmissionStanding.Listed => "listed",
        SubmissionStanding.Queued => "queued",
        _ => "unknown",
    };

    public static SubmittedGameView View(GameRecord game) => new(
        game.Id,
        game.Slug,
        game.Name,
        Listed: game is not { SubmittedAt: not null, CorroboratedAt: null },
        game.IsClaimed,
        ApiRoutes.Page(game.Slug),
        ApiRoutes.Game(game.Id),
        $"{ApiRoutes.Page(game.Slug)}/claim");

    /// <summary>A body that is not JSON, or not this shape, is read as nothing and refused as malformed.</summary>
    private static async Task<SubmissionRequest?> ReadAsync(HttpContext context)
    {
        try
        {
            return await context.Request.ReadFromJsonAsync<SubmissionRequest>(ApiJson.Options, context.RequestAborted);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            return null;
        }
    }
}
