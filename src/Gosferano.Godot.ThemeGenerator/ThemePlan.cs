using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// Every value a theme will carry, before any of it is a Godot object
/// </summary>
/// <remarks>
/// <para>
/// A plan is plain data: colours are <see cref="Color"/> structs, icons and sounds are resource paths, and fonts and
/// style boxes are <see cref="FontRecipe"/> and <see cref="StyleRecipe"/> records. Nothing in it has been
/// loaded or allocated through the engine, so composing a theme is ordinary code that can be run and
/// asserted on in a unit test — only <see cref="ThemeComposer.Realise"/> needs Godot.
/// </para>
/// <para>
/// Keyed the way a theme is: by the type a control looks itself up as, and the item name within it.
/// </para>
/// </remarks>
public sealed class ThemePlan
{
    public FontRecipe? DefaultFont { get; init; }
    public int? DefaultFontSize { get; init; }

    /// <summary>Each variation and the type it inherits everything it does not state from</summary>
    public required IReadOnlyDictionary<string, string> VariationBases { get; init; }

    public required IReadOnlyDictionary<ThemeItem, Color> Colours { get; init; }
    public required IReadOnlyDictionary<ThemeItem, int> Constants { get; init; }
    public required IReadOnlyDictionary<ThemeItem, int> FontSizes { get; init; }
    public required IReadOnlyDictionary<ThemeItem, FontRecipe> Fonts { get; init; }
    public required IReadOnlyDictionary<ThemeItem, string> Icons { get; init; }
    public required IReadOnlyDictionary<ThemeItem, StyleRecipe> Styles { get; init; }
    public required IReadOnlyDictionary<ThemeItem, string> Sounds { get; init; }

    /// <summary>Every type the plan says anything about, variations included</summary>
    public IEnumerable<string> Types =>
        Colours
            .Keys.Concat(Constants.Keys)
            .Concat(FontSizes.Keys)
            .Concat(Fonts.Keys)
            .Concat(Icons.Keys)
            .Concat(Styles.Keys)
            .Concat(Sounds.Keys)
            .Select(item => item.Type)
            .Concat(VariationBases.Keys)
            .Distinct()
            .Order();
}

/// <summary>One slot in a theme: the type that looks it up, and the name it looks up</summary>
public readonly record struct ThemeItem(string Type, string Name);
