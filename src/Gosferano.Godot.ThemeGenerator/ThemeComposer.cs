using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// Runs a definition against its tokens, and turns the result into a Godot <see cref="Theme"/>
/// </summary>
public static class ThemeComposer
{
    /// <summary>Compose without touching the engine, which is what a test does</summary>
    public static ThemePlan Plan<TTokens>(IThemeDefinition<TTokens> definition, TTokens tokens)
    {
        var draft = new ThemeDraft();
        definition.Compose(draft, tokens);
        return draft.Build();
    }

    public static Theme Build<TTokens>(IThemeDefinition<TTokens> definition, TTokens tokens) =>
        Realise(Plan(definition, tokens));

    /// <summary>
    /// Fill <paramref name="theme"/> from a plan, clearing whatever it held
    /// </summary>
    /// <remarks>
    /// Takes a theme rather than only returning one so a generator can rewrite a resource in place and
    /// keep its UID, which the scenes referencing it depend on.
    /// </remarks>
    public static void Apply(Theme theme, ThemePlan plan)
    {
        theme.Clear();

        // Fonts are realised through one cache for the same reason style boxes are: two slots given
        // equal recipes share a sub-resource rather than carrying a copy each.
        Dictionary<FontRecipe, Font> fonts = [];

        if (plan.DefaultFont is { } defaultFont)
        {
            theme.DefaultFont = Realise(fonts, defaultFont);
        }

        if (plan.DefaultFontSize is { } fontSize)
        {
            theme.DefaultFontSize = fontSize;
        }

        foreach ((string variation, string baseType) in plan.VariationBases)
        {
            theme.SetTypeVariation(variation, baseType);
        }

        foreach ((ThemeItem item, Color value) in plan.Colours)
        {
            theme.SetColor(item.Name, item.Type, value);
        }

        foreach ((ThemeItem item, int value) in plan.Constants)
        {
            theme.SetConstant(item.Name, item.Type, value);
        }

        foreach ((ThemeItem item, int value) in plan.FontSizes)
        {
            theme.SetFontSize(item.Name, item.Type, value);
        }

        foreach ((ThemeItem item, FontRecipe font) in plan.Fonts)
        {
            theme.SetFont(item.Name, item.Type, Realise(fonts, font));
        }

        foreach ((ThemeItem item, string path) in plan.Icons)
        {
            theme.SetIcon(item.Name, item.Type, ResourceLoader.Load<Texture2D>(path));
        }

        foreach ((ThemeItem item, string path) in plan.Sounds)
        {
            theme.SetSound(item.Name, item.Type, ResourceLoader.Load<AudioStream>(path));
        }

        // Equal recipes become one style box. Two slots meant to match then cannot stop matching, and the
        // written resource holds one sub-resource for them instead of a copy each.
        Dictionary<StyleRecipe, StyleBox> boxes = [];

        foreach ((ThemeItem item, StyleRecipe recipe) in plan.Styles)
        {
            if (!boxes.TryGetValue(recipe, out StyleBox? box))
            {
                box = recipe.Realise();
                boxes[recipe] = box;
            }

            theme.SetStylebox(item.Name, item.Type, box);
        }
    }

    private static Font Realise(Dictionary<FontRecipe, Font> cache, FontRecipe recipe)
    {
        if (!cache.TryGetValue(recipe, out Font? font))
        {
            font = recipe.Realise();
            cache[recipe] = font;
        }

        return font;
    }

    public static Theme Realise(ThemePlan plan)
    {
        var theme = new Theme();
        Apply(theme, plan);
        return theme;
    }
}
