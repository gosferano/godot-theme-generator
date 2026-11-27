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
/// </remarks>
public abstract record StyleRecipe
{
    public abstract StyleBox Realise();
}

/// <summary>A filled box, which is what nearly everything is drawn with</summary>
public sealed record FlatStyle : StyleRecipe
{
    public Color Fill { get; init; } = new(0, 0, 0, 0);
    public Color? Border { get; init; }
    public Edges BorderWidth { get; init; } = Edges.None;

    /// <summary>
    /// Null leaves Godot's own value, which is -1 and means the box takes its padding from its border
    /// rather than claiming it has none. That is a different thing from <see cref="Edges.None"/>, and a
    /// box contributing only an outline to a control that spaces itself wants the first.
    /// </summary>
    public Edges? Padding { get; init; }

    public int CornerRadius { get; init; }

    /// <summary>How finely a radius is tessellated; null leaves Godot's default</summary>
    public int? CornerDetail { get; init; }

    public bool DrawCentre { get; init; } = true;
    public Edges Expand { get; init; } = Edges.None;
    public bool AntiAliased { get; init; } = true;

    public override StyleBox Realise()
    {
        var box = new StyleBoxFlat
        {
            BgColor = Fill,
            DrawCenter = DrawCentre,
            AntiAliasing = AntiAliased,
            BorderWidthLeft = BorderWidth.Left,
            BorderWidthTop = BorderWidth.Top,
            BorderWidthRight = BorderWidth.Right,
            BorderWidthBottom = BorderWidth.Bottom,
            ExpandMarginLeft = Expand.Left,
            ExpandMarginTop = Expand.Top,
            ExpandMarginRight = Expand.Right,
            ExpandMarginBottom = Expand.Bottom,
        };

        if (Border is { } colour)
        {
            box.BorderColor = colour;
        }

        if (Padding is { } padding)
        {
            box.ContentMarginLeft = padding.Left;
            box.ContentMarginTop = padding.Top;
            box.ContentMarginRight = padding.Right;
            box.ContentMarginBottom = padding.Bottom;
        }

        if (CornerRadius > 0)
        {
            box.SetCornerRadiusAll(CornerRadius);
        }

        if (CornerDetail is { } detail)
        {
            box.CornerDetail = detail;
        }

        return box;
    }
}

/// <summary>A rule, which is what a separator is made of</summary>
public sealed record LineStyle : StyleRecipe
{
    public Color Colour { get; init; } = new(0, 0, 0, 1);
    public int Thickness { get; init; } = 1;
    public bool Vertical { get; init; }
    public Edges? Padding { get; init; }

    public override StyleBox Realise()
    {
        var line = new StyleBoxLine
        {
            Color = Colour,
            Thickness = Thickness,
            Vertical = Vertical,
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
/// Nothing drawn, and optionally some space. What a state that should look like no state is made of.
/// </summary>
public sealed record EmptyStyle : StyleRecipe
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
