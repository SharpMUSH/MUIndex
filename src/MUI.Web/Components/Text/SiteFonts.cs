namespace MUI.Web.Components;

/// <summary>
/// The two faces the site's own type is set in: Hanken Grotesk for text and JetBrains Mono for the
/// kicker labels.
/// </summary>
/// <remarks>
/// <para>
/// <c>app.css</c> named both from the start and nothing loaded either, so every reader got their
/// system UI font and the header's width ladder was tuned against whichever one the reviewer had.
/// </para>
/// <para>
/// Fontsource's variable builds from jsDelivr, the same source and the same pinning as
/// <see cref="ScreenFonts"/>: an exact version, checked with subresource integrity. One file per
/// script slice covers every weight, and each slice carries a <c>unicode-range</c>, so a page in
/// English fetches the Latin slice and nothing else. <c>font-display: swap</c> is set by the
/// stylesheet, so text is never held back waiting for it.
/// </para>
/// </remarks>
public static class SiteFonts
{
    /// <summary>One face's stylesheet, and the hash that pins its content.</summary>
    public sealed record Face(string Href, string Integrity);

    private const string Version = "5.3.0";

    /// <summary>Text: <c>--sans</c>.</summary>
    public static readonly Face Sans = Of("hanken-grotesk", "sha384-LK4Cy9y5L8rLh+rP5R7d6jLROKH3Hsdtv2AKNiN1JSQukzAXF+m6fdYfuALHo5Bn");

    /// <summary>The kicker labels: <c>--kick</c>.</summary>
    public static readonly Face Kick = Of("jetbrains-mono", "sha384-bNykZ+bGB4FclZiYvLmgUfE8clWCvZlLOJ3v63czgIEgamTe0EhkaLXIbptJkvmW");

    /// <summary>Both, in the order the head links them.</summary>
    public static IReadOnlyList<Face> All { get; } = [Sans, Kick];

    private static Face Of(string family, string integrity) =>
        new($"https://cdn.jsdelivr.net/npm/@fontsource-variable/{family}@{Version}/index.css", integrity);
}
