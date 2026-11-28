using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// A style box described as a value, so one can be derived from another
/// </summary>
/// <remarks>
/// <para>
/// A <see cref="StyleBox"/> is a resource, and deriving one by copying and mutating risks changing every
/// slot it was already assigned to. A recipe is a record, so <c>normal with { Fill = brighter }</c> is a
/// hover state that cannot drift from what it was derived from, and the two differ in exactly the line
/// that says they do.
/// </para>
/// <para>
/// Being a record also gives structural equality, which is what lets the realiser hand two slots the same
/// style box when they were given equal recipes — one sub-resource in the written file rather than two
/// identical ones, with nobody having to hoist a variable to get it.
/// </para>
/// <para>
/// Nothing here touches the engine until <see cref="Realise"/>, so a theme can be composed, compared and
/// tested without Godot running.
/// </para>
/// <para>
/// The recipes below map every property their style box stores, and the type is open so that they do not
/// have to stay that way to be useful. A Godot release that adds a property, or a <see cref="StyleBox"/>
/// subclass drawing something Godot's four cannot, is a record in the consuming project rather than a
/// wait for a release here: derive, override <see cref="Realise"/>, and call <c>base.Realise()</c> for
/// everything that has not changed. The composer and the writer ask a recipe for nothing but its box, so
/// a type they have never seen flows through both untouched.
/// </para>
/// <para>
/// A derived record rather than a delegate on this one, deliberately. A property holding an
/// <see cref="Action{T}"/> would compare by reference, which would quietly cost the realiser the shared
/// sub-resource above; a derived record keeps structural equality, and the synthesised equality contract
/// is what makes it unequal to a base-type recipe carrying the same values.
/// </para>
/// </remarks>
public abstract record StyleRecipe
{
    public abstract StyleBox Realise();
}

/// <summary>A filled box, which is what nearly everything is drawn with</summary>
public record FlatStyle : StyleRecipe
{
    public Color Fill { get; init; } = new(0, 0, 0, 0);
    public Color? Border { get; init; }
    public Edges BorderWidth { get; init; } = Edges.None;

    /// <summary>Blend the border into the fill rather than meeting it at an edge</summary>
    public bool BorderBlend { get; init; }

    /// <summary>
    /// Null leaves Godot's own value, which is -1 and means the box takes its padding from its border
    /// rather than claiming it has none. That is a different thing from <see cref="Edges.None"/>, and a
    /// box contributing only an outline to a control that spaces itself wants the first.
    /// </summary>
    public Edges? Padding { get; init; }

    public Corners CornerRadius { get; init; } = Corners.None;

    /// <summary>How finely a radius is tessellated; null leaves Godot's default</summary>
    public int? CornerDetail { get; init; }

    public bool DrawCentre { get; init; } = true;
    public Edges Expand { get; init; } = Edges.None;

    /// <summary>Leans the whole box, which is how a box is made to look italic</summary>
    public Vector2 Skew { get; init; } = Vector2.Zero;

    /// <summary>Null draws no shadow, whatever <see cref="ShadowSize"/> says</summary>
    public Color? Shadow { get; init; }

    public int ShadowSize { get; init; }
    public Vector2 ShadowOffset { get; init; } = Vector2.Zero;

    public bool AntiAliased { get; init; } = true;

    /// <summary>How far the smoothing reaches; null leaves Godot's default</summary>
    public float? AntiAliasSize { get; init; }

    public override StyleBox Realise()
    {
        var box = new StyleBoxFlat
        {
            BgColor = Fill,
            DrawCenter = DrawCentre,
            AntiAliasing = AntiAliased,
            BorderBlend = BorderBlend,
            Skew = Skew,
            ShadowSize = ShadowSize,
            ShadowOffset = ShadowOffset,
            BorderWidthLeft = BorderWidth.Left,
            BorderWidthTop = BorderWidth.Top,
            BorderWidthRight = BorderWidth.Right,
            BorderWidthBottom = BorderWidth.Bottom,
            CornerRadiusTopLeft = CornerRadius.TopLeft,
            CornerRadiusTopRight = CornerRadius.TopRight,
            CornerRadiusBottomRight = CornerRadius.BottomRight,
            CornerRadiusBottomLeft = CornerRadius.BottomLeft,
            ExpandMarginLeft = Expand.Left,
            ExpandMarginTop = Expand.Top,
            ExpandMarginRight = Expand.Right,
            ExpandMarginBottom = Expand.Bottom,
        };

        if (Border is { } colour)
        {
            box.BorderColor = colour;
        }

        if (Shadow is { } shadow)
        {
            box.ShadowColor = shadow;
        }

        if (Padding is { } padding)
        {
            box.ContentMarginLeft = padding.Left;
            box.ContentMarginTop = padding.Top;
            box.ContentMarginRight = padding.Right;
            box.ContentMarginBottom = padding.Bottom;
        }

        if (CornerDetail is { } detail)
        {
            box.CornerDetail = detail;
        }

        if (AntiAliasSize is { } size)
        {
            box.AntiAliasingSize = size;
        }

        return box;
    }
}

/// <summary>A rule, which is what a separator is made of</summary>
public record LineStyle : StyleRecipe
{
    public Color Colour { get; init; } = new(0, 0, 0, 1);
    public int Thickness { get; init; } = 1;
    public bool Vertical { get; init; }

    /// <summary>How far the line reaches past its own ends, at the start and at the end</summary>
    public float GrowBegin { get; init; } = 1f;
    public float GrowEnd { get; init; } = 1f;

    public Edges? Padding { get; init; }

    public override StyleBox Realise()
    {
        var line = new StyleBoxLine
        {
            Color = Colour,
            Thickness = Thickness,
            Vertical = Vertical,
            GrowBegin = GrowBegin,
            GrowEnd = GrowEnd,
        };

        if (Padding is { } padding)
        {
            line.ContentMarginLeft = padding.Left;
            line.ContentMarginTop = padding.Top;
            line.ContentMarginRight = padding.Right;
            line.ContentMarginBottom = padding.Bottom;
        }

        return line;
    }
}

/// <summary>
/// A nine-sliced image, which is what a box that is drawn rather than filled is made of
/// </summary>
/// <remarks>
/// <see cref="TextureMargin"/> is the slice: the four distances in from the image's own edges that mark
/// off the corners, which are drawn at their own size, from the edges and centre, which are stretched or
/// tiled to fill whatever the control turned out to be. Leave it at <see cref="Edges.None"/> and the
/// whole image stretches, corners and all.
/// </remarks>
public record TextureStyle : StyleRecipe
{
    public required string TexturePath { get; init; }

    /// <summary>The nine-slice: how far in from each edge the corner reaches</summary>
    public Edges TextureMargin { get; init; } = Edges.None;

    public Edges Expand { get; init; } = Edges.None;

    /// <inheritdoc cref="FlatStyle.Padding"/>
    public Edges? Padding { get; init; }

    public StyleBoxTexture.AxisStretchMode HorizontalStretch { get; init; } = StyleBoxTexture.AxisStretchMode.Stretch;
    public StyleBoxTexture.AxisStretchMode VerticalStretch { get; init; } = StyleBoxTexture.AxisStretchMode.Stretch;

    /// <summary>Which part of the image to draw; null draws all of it</summary>
    public Rect2? Region { get; init; }

    /// <summary>
    /// Tints the image as it is drawn, which is what lets one frame serve several roles — the same way a
    /// colour on a <see cref="FlatStyle"/> does, rather than by shipping the image again in another hue.
    /// </summary>
    public Color Modulate { get; init; } = new(1, 1, 1, 1);

    public bool DrawCentre { get; init; } = true;

    public override StyleBox Realise()
    {
        var box = new StyleBoxTexture
        {
            Texture = ResourceLoader.Load<Texture2D>(TexturePath),
            DrawCenter = DrawCentre,
            ModulateColor = Modulate,
            AxisStretchHorizontal = HorizontalStretch,
            AxisStretchVertical = VerticalStretch,
            TextureMarginLeft = TextureMargin.Left,
            TextureMarginTop = TextureMargin.Top,
            TextureMarginRight = TextureMargin.Right,
            TextureMarginBottom = TextureMargin.Bottom,
            ExpandMarginLeft = Expand.Left,
            ExpandMarginTop = Expand.Top,
            ExpandMarginRight = Expand.Right,
            ExpandMarginBottom = Expand.Bottom,
        };

        if (Region is { } region)
        {
            box.RegionRect = region;
        }

        if (Padding is { } padding)
        {
            box.ContentMarginLeft = padding.Left;
            box.ContentMarginTop = padding.Top;
            box.ContentMarginRight = padding.Right;
            box.ContentMarginBottom = padding.Bottom;
        }

        return box;
    }
}

/// <summary>
/// Nothing drawn, and optionally some space. What a state that should look like no state is made of.
/// </summary>
public record EmptyStyle : StyleRecipe
{
    public Edges? Padding { get; init; }

    public override StyleBox Realise()
    {
        var empty = new StyleBoxEmpty();

        if (Padding is { } padding)
        {
            empty.ContentMarginLeft = padding.Left;
            empty.ContentMarginTop = padding.Top;
            empty.ContentMarginRight = padding.Right;
            empty.ContentMarginBottom = padding.Bottom;
        }

        return empty;
    }
}
