using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// A font described as a value, for the same reasons a <see cref="StyleRecipe"/> is
/// </summary>
/// <remarks>
/// Open to derivation on the same terms: override <see cref="Realise"/> and call <c>base.Realise()</c>
/// for the rest.
/// </remarks>
public abstract record FontRecipe
{
    public abstract Font Realise();
}

/// <summary>A font file, as it is on disk</summary>
public record FontResource : FontRecipe
{
    public required string ResourcePath { get; init; }

    public override Font Realise() => ResourceLoader.Load<Font>(ResourcePath);
}

/// <summary>
/// A font file asked to draw itself differently
/// </summary>
/// <remarks>
/// What a bold heading is made of when the family ships one weight. <see cref="Embolden"/> thickens the
/// strokes of the face already loaded, so a second file is a choice rather than the price of a heading —
/// and where a real bold is shipped, that file is a <see cref="FontResource"/> and the difference does
/// not reach anything that reads a font.
/// </remarks>
public record VariedFont : FontRecipe
{
    public required FontRecipe Of { get; init; }

    /// <summary>How much to thicken; around 0.6 is a bold, and a negative value thins</summary>
    public float Embolden { get; init; }

    /// <summary>
    /// Leans the glyphs, which is how an oblique is made from an upright face. Null leaves them upright.
    /// </summary>
    public Transform2D? Transform { get; init; }

    /// <summary>Extra space above and below each line, which is how line height is set</summary>
    public int SpacingTop { get; init; }
    public int SpacingBottom { get; init; }

    /// <summary>Extra space at a space, and between every pair of glyphs</summary>
    public int SpacingSpace { get; init; }
    public int SpacingGlyph { get; init; }

    public override Font Realise()
    {
        var varied = new FontVariation
        {
            BaseFont = Of.Realise(),
            VariationEmbolden = Embolden,
            SpacingTop = SpacingTop,
            SpacingBottom = SpacingBottom,
            SpacingSpace = SpacingSpace,
            SpacingGlyph = SpacingGlyph,
        };

        if (Transform is { } transform)
        {
            varied.VariationTransform = transform;
        }

        return varied;
    }
}
