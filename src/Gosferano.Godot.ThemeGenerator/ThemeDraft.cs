using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// Collects a <see cref="ThemePlan"/>, one scope at a time
/// </summary>
/// <remarks>
/// <para>
/// The two things that make a theme resource repetitive are that a value cannot be named and that an
/// assignment reaches one slot at a time. A draft answers both: the value is whatever expression the
/// caller passes, and <see cref="On(string[])"/> fans one out across every item name and every type that
/// shares it, so the colour that reached twenty-four slots is written once.
/// </para>
/// <para>
/// Assigning the same slot twice is the later call winning, deliberately: a definition that states a
/// family and then overrides one member of it reads in the order it happens.
/// </para>
/// </remarks>
public sealed class ThemeDraft
{
    private readonly Dictionary<string, string> _variationBases = [];
    private readonly Dictionary<ThemeItem, Color> _colours = [];
    private readonly Dictionary<ThemeItem, int> _constants = [];
    private readonly Dictionary<ThemeItem, int> _fontSizes = [];
    private readonly Dictionary<ThemeItem, FontRecipe> _fonts = [];
    private readonly Dictionary<ThemeItem, string> _icons = [];
    private readonly Dictionary<ThemeItem, StyleRecipe> _styles = [];
    private readonly Dictionary<ThemeItem, string> _sounds = [];

    private FontRecipe? _defaultFont;
    private int? _defaultFontSize;

    /// <summary>
    /// The font and size every control falls back to
    /// </summary>
    /// <remarks>
    /// Worth setting even when it looks redundant: a theme's default size reaches every type that does
    /// not state its own, so stating it per type is work that only creates somewhere for the two to
    /// disagree.
    /// </remarks>
    public ThemeDraft DefaultFont(FontRecipe font, int size)
    {
        _defaultFont = font;
        _defaultFontSize = size;
        return this;
    }

    /// <inheritdoc cref="DefaultFont(FontRecipe, int)"/>
    public ThemeDraft DefaultFont(string resourcePath, int size) =>
        DefaultFont(new FontResource { ResourcePath = resourcePath }, size);

    /// <summary>Everything said next applies to each of <paramref name="types"/></summary>
    public TypeScope On(params string[] types) => new(this, types);

    /// <summary>
    /// Declare a variation and what it inherits from
    /// </summary>
    /// <remarks>
    /// A variation with no base inherits nothing, so it has to restate everything the control it is put
    /// on already had — which is how a heading ends up carrying a copy of the body colour. Naming the
    /// base is what makes the variation only the difference.
    /// </remarks>
    public TypeScope Variation(string name, string of)
    {
        _variationBases[name] = of;
        return new TypeScope(this, [name]);
    }

    public ThemePlan Build() =>
        new()
        {
            DefaultFont = _defaultFont,
            DefaultFontSize = _defaultFontSize,
            VariationBases = new Dictionary<string, string>(_variationBases),
            Colours = new Dictionary<ThemeItem, Color>(_colours),
            Constants = new Dictionary<ThemeItem, int>(_constants),
            FontSizes = new Dictionary<ThemeItem, int>(_fontSizes),
            Fonts = new Dictionary<ThemeItem, FontRecipe>(_fonts),
            Icons = new Dictionary<ThemeItem, string>(_icons),
            Styles = new Dictionary<ThemeItem, StyleRecipe>(_styles),
            Sounds = new Dictionary<ThemeItem, string>(_sounds),
        };

    internal void SetColour(string type, string item, Color value) => _colours[new ThemeItem(type, item)] = value;

    internal void SetConstant(string type, string item, int value) => _constants[new ThemeItem(type, item)] = value;

    internal void SetFontSize(string type, string item, int value) => _fontSizes[new ThemeItem(type, item)] = value;

    internal void SetFont(string type, string item, FontRecipe font) => _fonts[new ThemeItem(type, item)] = font;

    internal void SetIcon(string type, string item, string path) => _icons[new ThemeItem(type, item)] = path;

    internal void SetStyle(string type, string item, StyleRecipe recipe) => _styles[new ThemeItem(type, item)] = recipe;

    internal void SetSound(string type, string item, string path) => _sounds[new ThemeItem(type, item)] = path;
}

/// <summary>
/// The types a run of assignments applies to
/// </summary>
/// <remarks>
/// Every method takes the value first and the item names after, because the names are the part that
/// repeats: a control's eleven ways of saying "text" take one colour between them.
/// </remarks>
public sealed class TypeScope
{
    private readonly ThemeDraft _draft;
    private readonly string[] _types;

    internal TypeScope(ThemeDraft draft, string[] types)
    {
        _draft = draft;
        _types = types;
    }

    public TypeScope Colour(Color value, params string[] items) =>
        Each(items, (type, item) => _draft.SetColour(type, item, value));

    public TypeScope Constant(int value, params string[] items) =>
        Each(items, (type, item) => _draft.SetConstant(type, item, value));

    /// <summary>With no item named, the one every control reads: <c>font_size</c></summary>
    public TypeScope FontSize(int value, params string[] items) =>
        Each(items.Length == 0 ? ["font_size"] : items, (type, item) => _draft.SetFontSize(type, item, value));

    /// <summary>With no item named, the one every control reads: <c>font</c></summary>
    public TypeScope Font(FontRecipe font, params string[] items) =>
        Each(items.Length == 0 ? ["font"] : items, (type, item) => _draft.SetFont(type, item, font));

    /// <inheritdoc cref="Font(FontRecipe, string[])"/>
    public TypeScope Font(string resourcePath, params string[] items) =>
        Font(new FontResource { ResourcePath = resourcePath }, items);

    public TypeScope Icon(string resourcePath, params string[] items) =>
        Each(items, (type, item) => _draft.SetIcon(type, item, resourcePath));

    public TypeScope Style(StyleRecipe recipe, params string[] items) =>
        Each(items, (type, item) => _draft.SetStyle(type, item, recipe));

    public TypeScope Sound(string resourcePath, params string[] items) =>
        Each(items, (type, item) => _draft.SetSound(type, item, resourcePath));

    /// <summary>Move on to other types, so a definition reads as one run of statements</summary>
    public TypeScope On(params string[] types) => _draft.On(types);

    /// <inheritdoc cref="ThemeDraft.Variation"/>
    public TypeScope Variation(string name, string of) => _draft.Variation(name, of);

    /// <inheritdoc cref="ThemeDraft.DefaultFont(FontRecipe, int)"/>
    public TypeScope DefaultFont(FontRecipe font, int size)
    {
        _draft.DefaultFont(font, size);
        return this;
    }

    /// <inheritdoc cref="ThemeDraft.DefaultFont(FontRecipe, int)"/>
    public TypeScope DefaultFont(string resourcePath, int size) =>
        DefaultFont(new FontResource { ResourcePath = resourcePath }, size);

    public ThemePlan Build() => _draft.Build();

    private TypeScope Each(string[] items, Action<string, string> assign)
    {
        foreach (string type in _types)
        {
            foreach (string item in items)
            {
                assign(type, item);
            }
        }

        return this;
    }
}
