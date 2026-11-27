using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// The stops of one ramp, darkest first
/// </summary>
/// <remarks>
/// <para>
/// An interface drawn from a ramp can name its colours by position — a surface is a stop, a border is a
/// stop or two further along — and then re-colour by being handed a different ramp. Naming the colour
/// instead means every role has to be rewritten to change the palette, which is the state a hand-written
/// theme resource is permanently in.
/// </para>
/// <para>
/// Indexing is clamped rather than throwing. A ramp with fewer stops than a definition reaches for
/// flattens towards its ends, which is a worse-looking interface rather than one that does not start.
/// </para>
/// </remarks>
public sealed record ColourRamp
{
    public required IReadOnlyList<Color> Stops { get; init; }

    public int Count => Stops.Count;

    public Color this[int stop] => Stops[Math.Clamp(stop, 0, Stops.Count - 1)];

    /// <summary>
    /// The same stops the other way up, which is the cheapest form a light mode takes: every role keeps
    /// the position it had and the positions now mean the opposite
    /// </summary>
    public ColourRamp Reversed() => this with { Stops = Stops.Reverse().ToArray() };
}
