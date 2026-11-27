namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// Four lengths, one per side
/// </summary>
/// <remarks>
/// A style box spells each of these out four times over — a border width, a content margin and an expand
/// margin are twelve properties between them, and nearly always three numbers. Naming the group is most
/// of what makes a style readable.
/// </remarks>
public readonly record struct Edges(int Left, int Top, int Right, int Bottom)
{
    public static Edges None { get; } = new(0, 0, 0, 0);

    public static Edges All(int length) => new(length, length, length, length);

    /// <summary>Different across than down, which is what padding usually is</summary>
    public static Edges Symmetric(int across, int down) => new(across, down, across, down);

    public static Edges AtBottom(int length) => new(0, 0, 0, length);

    public static Edges AtTop(int length) => new(0, length, 0, 0);
}
