namespace MUI.Discovery;

/// <summary>Where an address stands with us, as a game server asking about itself is told it.</summary>
public enum SubmissionStanding
{
    /// <summary>A game answers there. <see cref="SubmissionLookupResult.GameId"/> names it.</summary>
    Listed,

    /// <summary>The registry holds the address, which has not answered for itself yet.</summary>
    Queued,

    /// <summary>We have never been told about the address.</summary>
    Unknown,
}

/// <summary>What <see cref="SubmissionLookup"/> found for one address.</summary>
public sealed record SubmissionLookupResult(
    SubmissionStanding Standing,
    SubmittedAddress Address,
    Guid? GameId = null);

/// <summary>
/// The read half of the submission surface: where an address stands, without submitting it.
/// </summary>
/// <remarks>
/// <b>It answers exactly what a second submission would.</b> <see cref="AddressIntake"/> already tells
/// a submitter that an address is listed (and which game) or queued; this asks the same two stores
/// in the same order and nothing else, so it is no new oracle. It exists so a game server that
/// submitted itself can follow the address to a listing without spending its submission bound on
/// asking — a submission takes a slot, a look does not.
/// <para>
/// No resolver and no opt-out gate: those decide whether we would <em>dial</em> an address, and a
/// lookup dials nothing.
/// </para>
/// </remarks>
public sealed class SubmissionLookup(ICrawlTargetRepository targets, IEndpointDirectory endpoints)
{
    /// <returns><see langword="null"/> when the host and port do not read as an address.</returns>
    public async Task<SubmissionLookupResult?> FindAsync(string? host, string? port, CancellationToken ct = default)
    {
        if (!SubmittedAddressReader.TryRead(host, port, out var address))
        {
            return null;
        }

        if (await endpoints.ByAddressAsync(address.Host, address.Port, ct).ConfigureAwait(false) is { } known)
        {
            return new SubmissionLookupResult(SubmissionStanding.Listed, address, known.GameId);
        }

        return await targets.ByAddressAsync(address.Host, address.Port, ct).ConfigureAwait(false) is not null
            ? new SubmissionLookupResult(SubmissionStanding.Queued, address)
            : new SubmissionLookupResult(SubmissionStanding.Unknown, address);
    }
}
