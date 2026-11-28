namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// Four radii, one per corner
/// </summary>
/// <remarks>
/// One number for all four is what a box usually wants, and <see cref="All"/> says so in a word. The
/// three that are not that number are the reason this is a type rather than an int: a tab is round at the
/// top and square where it meets the page, and a box that can only be uniformly round cannot be a tab.
/// </remarks>
public readonly record struct Corners(int TopLeft, int TopRight, int BottomRight, int BottomLeft)
{
    public static Corners None { get; } = new(0, 0, 0, 0);

    public static Corners All(int radius) => new(radius, radius, radius, radius);

    /// <summary>Round above, square below — a tab, or a header sitting on a panel</summary>
    public static Corners AtTop(int radius) => new(radius, radius, 0, 0);

    public static Corners AtBottom(int radius) => new(0, 0, radius, radius);
}
