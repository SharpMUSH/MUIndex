using System.Text;

using MUI.Crawl;

namespace MUI.Crawl.Tests;

/// <summary>
/// Which encoding a session's bytes are read with, pinned against bytes a real server really sent.
/// </summary>
/// <remarks>
/// The fixture is a real line of GBK from a server that negotiated UTF-8 CHARSET and then sent GBK
/// anyway — the whole class of bug is a disagreement between what a server declares and what it
/// sends, and only a real server produces one. What is defended is not "we render Chinese"; it is
/// that a byte we cannot read is never replaced by <c>U+FFFD</c> on the way in, which is unrecoverable.
/// </remarks>
public class WireEncodingTests
{
    /// <summary>
    /// <c>----====   北  大  侠  客  行  ====----</c>, exactly as it came off the wire.
    /// </summary>
    private static readonly byte[] PkuxkxTitle =
    [
        0x1B, 0x5B, 0x31, 0x3B, 0x33, 0x36, 0x6D, 0x2D, 0x2D, 0x2D, 0x2D, 0x3D, 0x3D, 0x3D, 0x3D,
        0x20, 0x20, 0x20, 0xB1, 0xB1, 0x20, 0x20, 0xB4, 0xF3, 0x20, 0x20, 0xCF, 0xC0, 0x20, 0x20,
        0xBF, 0xCD, 0x20, 0x20, 0xD0, 0xD0, 0x20, 0x20, 0x3D, 0x3D, 0x3D, 0x3D, 0x2D, 0x2D, 0x2D,
        0x2D, 0x1B, 0x5B, 0x30, 0x6D,
    ];

    private static readonly byte[] Ascii = "By what name do you wish to be known?"u8.ToArray();

    /// <summary>
    /// The bug this type exists for, stated as a test: nothing it produces contains a replacement
    /// character, whatever the bytes were.
    /// </summary>
    /// <remarks>
    /// <c>Encoding.UTF8.GetString</c> — the default instance, with its replacing fallback — turns
    /// this line into eleven <c>U+FFFD</c>, asserted here so a future simplification back to it fails.
    /// </remarks>
    [Test]
    public async Task BytesThatAreNotUtf8AreNeverReplacedWithU00FFFD()
    {
        await Assert.That(Encoding.UTF8.GetString(PkuxkxTitle)).Contains("�");

        var reading = WireEncoding.Read([PkuxkxTitle]);

        await Assert.That(reading.Lines[0]).DoesNotContain("�");
    }

    /// <summary>
    /// A session whose bytes are not well-formed UTF-8 falls back to Latin-1, and Latin-1 keeps the
    /// bytes — so a later override can repair the screen exactly rather than approximately.
    /// </summary>
    [Test]
    public async Task TheFallbackIsReversible()
    {
        var reading = WireEncoding.Read([PkuxkxTitle]);

        await Assert.That(reading.Charset).IsEqualTo("iso-8859-1");
        await Assert.That(reading.Source).IsEqualTo(WireCharset.Undetermined);

        // The whole point of Latin-1 rather than windows-1252: every byte survives the round trip,
        // so the original wire bytes are still in the stored string.
        await Assert.That(Encoding.Latin1.GetBytes(reading.Lines[0])).IsEquivalentTo(PkuxkxTitle);
    }

    /// <summary>An operator's override is honoured, and it is the thing that makes the screen right.</summary>
    /// <remarks>
    /// The recorded name is the encoding's, not the operator's: <c>gbk</c>, <c>GBK</c> and
    /// <c>gb2312</c> all resolve to code page 936, whose <see cref="Encoding.WebName"/> is
    /// <c>gb2312</c>, so every spelling lands in the catalogue as one value instead of three.
    /// </remarks>
    [Test]
    public async Task AnOverrideReadsWhatTheServerActuallySent()
    {
        var reading = WireEncoding.Read([PkuxkxTitle], "gbk");

        await Assert.That(reading.Source).IsEqualTo(WireCharset.Overridden);
        await Assert.That(reading.Charset).IsEqualTo("gb2312");
        await Assert.That(WireEncoding.Read([PkuxkxTitle], "GB2312").Charset).IsEqualTo("gb2312");
        await Assert.That(reading.Lines[0]).Contains("北  大  侠  客  行");

        // The SGR is content and survives the decode, because the connect screen is rendered as the
        // game sent it.
        await Assert.That(reading.Lines[0]).StartsWith("\u001b[1;36m");
    }

    /// <summary>
    /// Well-formed UTF-8 is read as UTF-8 without anybody being asked, because a strict decoder
    /// proves it rather than guessing it.
    /// </summary>
    [Test]
    public async Task WellFormedUtf8NeedsNoOverride()
    {
        var utf8 = Encoding.UTF8.GetBytes("Café Noir — 北大侠客行");

        var reading = WireEncoding.Read([utf8]);

        await Assert.That(reading.Charset).IsEqualTo("utf-8");
        await Assert.That(reading.Lines[0]).IsEqualTo("Café Noir — 北大侠客行");
    }

    /// <summary>
    /// The decision is taken over the whole session, not line by line.
    /// </summary>
    /// <remarks>
    /// This is the case that makes per-line decoding wrong: the ASCII prompt is well-formed UTF-8
    /// and the title line is not, and reading each on its own merits would render one screen in two
    /// encodings. A screen is one thing a server sent and it gets one answer.
    /// </remarks>
    [Test]
    public async Task OneScreenGetsOneAnswer()
    {
        var reading = WireEncoding.Read([Ascii, PkuxkxTitle, Ascii]);

        await Assert.That(reading.Charset).IsEqualTo("iso-8859-1");
        await Assert.That(reading.Lines).Count().IsEqualTo(3);

        // Pure ASCII is identical under both, which is why it could not have decided this alone.
        await Assert.That(reading.Lines[0]).IsEqualTo("By what name do you wish to be known?");
    }

    /// <summary>
    /// The session is the unit, not the screen: bytes that never appear on the connect screen still
    /// decide how the connect screen is read.
    /// </summary>
    /// <remarks>
    /// A game can have an ASCII login prompt and a name in GBK, and MSSP is where that name arrives.
    /// Deciding from the screen alone would call this session UTF-8 on the strength of the ASCII —
    /// true of those bytes, wrong about the connection — and every MSSP value would then be read with
    /// an encoding the evidence for was never consulted.
    /// </remarks>
    [Test]
    public async Task BytesFromElsewhereInTheSessionDecideItToo()
    {
        var reading = WireEncoding.Read([Ascii], alsoFromThisSession: [PkuxkxTitle]);

        await Assert.That(reading.Charset).IsEqualTo("iso-8859-1");

        // Only the screen is handed back; the other bytes informed the decision and are the caller's
        // to decode with it.
        await Assert.That(reading.Lines).Count().IsEqualTo(1);
        await Assert.That(reading.Encoding.WebName).IsEqualTo("iso-8859-1");
    }

    /// <summary>
    /// A screen with nothing but ASCII in it is UTF-8, which is true and says nothing about the
    /// server — the point is that it does not fall to the 8-bit path for want of evidence.
    /// </summary>
    [Test]
    public async Task AsciiIsUtf8()
    {
        await Assert.That(WireEncoding.Read([Ascii]).Charset).IsEqualTo("utf-8");
    }

    /// <summary>
    /// An override naming an encoding this runtime does not have is ignored rather than fatal.
    /// </summary>
    /// <remarks>
    /// It is a line of operator text. A typo in one must leave the probe reading bytes the ordinary
    /// way — the alternative is a mistyped override taking a game's screen off the site until
    /// somebody notices.
    /// </remarks>
    [Test]
    public async Task ANonsenseOverrideIsIgnoredAndTheProbeStillReads()
    {
        await Assert.That(WireEncoding.Override("not-an-encoding")).IsNull();
        await Assert.That(WireEncoding.Override("  ")).IsNull();
        await Assert.That(WireEncoding.Override(null)).IsNull();

        var reading = WireEncoding.Read([PkuxkxTitle], "not-an-encoding");

        await Assert.That(reading.Source).IsEqualTo(WireCharset.Undetermined);
        await Assert.That(reading.Charset).IsEqualTo("iso-8859-1");
    }

    /// <summary>
    /// The legacy code pages resolve at all, which they do not without
    /// <c>CodePagesEncodingProvider</c> — measured, because the package reference that supplies it
    /// raises an NU1510 saying it is unnecessary.
    /// </summary>
    [Test]
    [Arguments("gbk")]
    [Arguments("big5")]
    [Arguments("euc-kr")]
    [Arguments("shift_jis")]
    [Arguments("windows-1251")]
    [Arguments("koi8-r")]
    public async Task TheLegacyCodePagesAreRegistered(string name)
    {
        await Assert.That(WireEncoding.Override(name)).IsNotNull();
    }

    /// <summary>
    /// Why there is no detection ladder, kept as an executable statement rather than a comment.
    /// </summary>
    /// <remarks>
    /// Both decoders accept these bytes, so validity cannot separate the two — any automatic choice
    /// would rest on scoring how plausible the output looks, which is a coin flip on a short screen,
    /// and a coin flip written into a game's public record is rule 5. The operator decides.
    /// </remarks>
    [Test]
    public async Task GbkAndBig5BothAcceptTheseBytesAndMeanDifferentThings()
    {
        var asGbk = WireEncoding.Read([PkuxkxTitle], "gbk").Lines[0];
        var asBig5 = WireEncoding.Read([PkuxkxTitle], "big5").Lines[0];

        await Assert.That(asGbk).IsNotEqualTo(asBig5);
        await Assert.That(asGbk).Contains("北");
        await Assert.That(asBig5).DoesNotContain("北");
    }

    // ── A report in an encoding of its own ───────────────────────────────────────────────────────

    /// <summary>
    /// <c>Doom of Lost Kingdoms (失落的國度)</c> as <c>doom.twmuds.com:4000</c> sends it in MSSP:
    /// UTF-8, and not well-formed Big5.
    /// </summary>
    private static readonly byte[] DoomReportName =
    [
        0x44, 0x6F, 0x6F, 0x6D, 0x20, 0x6F, 0x66, 0x20, 0x4C, 0x6F, 0x73, 0x74, 0x20, 0x4B, 0x69,
        0x6E, 0x67, 0x64, 0x6F, 0x6D, 0x73, 0x20, 0x28, 0xE5, 0xA4, 0xB1, 0xE8, 0x90, 0xBD, 0xE7,
        0x9A, 0x84, 0xE5, 0x9C, 0x8B, 0xE5, 0xBA, 0xA6, 0x29,
    ];

    /// <summary><c>歡迎來到</c> from the same host's connect screen, in Big5, and not UTF-8 at all.</summary>
    private static readonly byte[] DoomScreenWelcome =
        [0xC5, 0x77, 0xAA, 0xEF, 0xA8, 0xD3, 0xA8, 0xEC];

    /// <summary>
    /// The case this exists for: one session, two channels, and no single encoding that reads both.
    /// </summary>
    /// <remarks>
    /// Measured at <c>doom.twmuds.com:4000</c> on 2026-09-06. Its world text is Big5 because the game
    /// is; its report is UTF-8 because a report is generally a config file somebody wrote in a modern
    /// editor. Before this override existed, a staff <c>CHARSET</c> of Big5 read the screen correctly
    /// and turned the name into <c>Doom of Lost Kingdoms (憭梯??摨?</c> — lossily, so the bytes could
    /// not be recovered afterwards.
    /// </remarks>
    [Test]
    public async Task AReportOverrideReadsTheReportWithoutMovingTheScreen()
    {
        var reading = WireEncoding.Read(
            [DoomScreenWelcome], "big5", [DoomReportName], msspOverrideName: "utf-8");

        await Assert.That(reading.Lines[0]).IsEqualTo("歡迎來到");
        await Assert.That(reading.Encoding.WebName).IsEqualTo("big5");

        await Assert.That(reading.MsspEncoding.GetString(DoomReportName))
            .IsEqualTo("Doom of Lost Kingdoms (失落的國度)");
    }

    /// <summary>
    /// A report whose own bytes prove UTF-8 is read as UTF-8 when the screen's do not, with no
    /// override and without moving the screen.
    /// </summary>
    /// <remarks>
    /// <c>210.59.236.38:5500</c> on 2026-11-29: a Big5 screen, a UTF-8 report, and nobody had set
    /// <c>CHARSET-MSSP</c>. Its name <c>時空幻境</c> was read as Latin-1 and listed under the slug
    /// <c>ae-c-a-a</c>.
    /// </remarks>
    [Test]
    public async Task AReportThatProvesUtf8IsReadAsUtf8BesideABig5Screen()
    {
        var reading = WireEncoding.Read([DoomScreenWelcome], alsoFromThisSession: [DoomReportName]);

        await Assert.That(reading.Source).IsEqualTo(WireCharset.Undetermined);
        await Assert.That(reading.Charset).IsEqualTo("iso-8859-1");
        await Assert.That(reading.MsspEncoding.GetString(DoomReportName))
            .IsEqualTo("Doom of Lost Kingdoms (失落的國度)");
    }

    /// <summary>And the same beside a screen an operator has named, which it also leaves alone.</summary>
    [Test]
    public async Task AReportThatProvesUtf8IsReadAsUtf8BesideAnOverriddenScreen()
    {
        var reading = WireEncoding.Read([DoomScreenWelcome], "big5", [DoomReportName]);

        await Assert.That(reading.Lines[0]).IsEqualTo("歡迎來到");
        await Assert.That(reading.MsspEncoding.GetString(DoomReportName))
            .IsEqualTo("Doom of Lost Kingdoms (失落的國度)");
    }

    /// <summary>
    /// A report that is all ASCII proves nothing, and one with a single value that is not UTF-8
    /// proves nothing about the rest: both keep the session's encoding.
    /// </summary>
    [Test]
    public async Task AReportThatProvesNothingKeepsTheSessionEncoding()
    {
        var ascii = WireEncoding.Read([PkuxkxTitle], alsoFromThisSession: [Ascii]);
        var mixed = WireEncoding.Read([PkuxkxTitle], alsoFromThisSession: [DoomReportName, PkuxkxTitle]);

        await Assert.That(ascii.MsspEncoding).IsEqualTo(ascii.Encoding);
        await Assert.That(mixed.MsspEncoding).IsEqualTo(mixed.Encoding);
    }

    /// <summary>
    /// With nothing said about the report, it is read with whatever the session settled on — so the
    /// games nobody has touched decode exactly as they did before this field existed.
    /// </summary>
    [Test]
    [Arguments(null, WireCharset.Undetermined)]
    [Arguments("gbk", WireCharset.Overridden)]
    public async Task WithoutAReportOverrideTheReportSharesTheSessionEncoding(
        string? charset, WireCharset expected)
    {
        var reading = WireEncoding.Read([PkuxkxTitle], charset);

        await Assert.That(reading.Source).IsEqualTo(expected);
        await Assert.That(reading.MsspEncoding).IsEqualTo(reading.Encoding);
    }

    /// <summary>And the same when the session proved itself UTF-8 rather than being told.</summary>
    [Test]
    public async Task AProvenSessionLendsItsEncodingToTheReportToo()
    {
        var reading = WireEncoding.Read([Ascii]);

        await Assert.That(reading.Source).IsEqualTo(WireCharset.Proven);
        await Assert.That(reading.MsspEncoding).IsEqualTo(reading.Encoding);
    }

    /// <summary>
    /// A report with a declared encoding stops voting on the screen's.
    /// </summary>
    /// <remarks>
    /// The vote exists to stop a report being read with an encoding nothing tested — see
    /// <see cref="BytesFromElsewhereInTheSessionDecideItToo"/>, which is the same input without the
    /// override and is pinned below. Once the report has been declared, its bytes are no longer
    /// evidence about the screen, and leaving the vote in would mean an operator who fixes a game's
    /// name drags its connect screen to Latin-1 in the same stroke.
    /// </remarks>
    [Test]
    public async Task ADeclaredReportNoLongerDecidesTheScreen()
    {
        var reading = WireEncoding.Read(
            [Ascii], alsoFromThisSession: [PkuxkxTitle], msspOverrideName: "gbk");

        await Assert.That(reading.Charset).IsEqualTo("utf-8");
        await Assert.That(reading.Source).IsEqualTo(WireCharset.Proven);
        await Assert.That(reading.MsspEncoding.WebName).IsEqualTo("gb2312");
    }

    /// <summary>
    /// The same input with nothing declared still reaches Latin-1 — the documented behaviour, pinned
    /// so this change cannot quietly widen into the default path.
    /// </summary>
    [Test]
    public async Task AnUndeclaredReportStillDecidesTheScreen()
    {
        var reading = WireEncoding.Read([Ascii], alsoFromThisSession: [PkuxkxTitle]);

        await Assert.That(reading.Charset).IsEqualTo("iso-8859-1");
        await Assert.That(reading.MsspEncoding).IsEqualTo(reading.Encoding);
    }

    /// <summary>
    /// A typo in the report override costs nothing, exactly as a typo in the screen's does: the
    /// report falls back to the session's encoding rather than the probe failing.
    /// </summary>
    [Test]
    public async Task ANonsenseReportOverrideFallsBackToTheSession()
    {
        var reading = WireEncoding.Read(
            [PkuxkxTitle], "gbk", msspOverrideName: "not-an-encoding");

        await Assert.That(reading.MsspEncoding).IsEqualTo(reading.Encoding);
        await Assert.That(reading.MsspEncoding.WebName).IsEqualTo("gb2312");
    }
}
