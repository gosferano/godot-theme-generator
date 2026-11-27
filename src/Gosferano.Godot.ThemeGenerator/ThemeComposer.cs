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

        if (plan.DefaultFontPath is { } fontPath)
        {
            theme.DefaultFont = ResourceLoader.Load<Font>(fontPath);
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

        foreach ((ThemeItem item, string path) in plan.Icons)
        {
            theme.SetIcon(item.Name, item.Type, ResourceLoader.Load<Texture2D>(path));
        }

        // Equal recipes become one style box. Two slots meant to match then cannot stop matching, and the
        // written resource holds one sub-resource for them instead of a copy each.
        Dictionary<StyleRecipe, StyleBox> realised = [];

        foreach ((ThemeItem item, StyleRecipe recipe) in plan.Styles)
        {
            if (!realised.TryGetValue(recipe, out StyleBox? box))
            {
                box = recipe.Realise();
                realised[recipe] = box;
            }

            theme.SetStylebox(item.Name, item.Type, box);
        }
    }

    public static Theme Realise(ThemePlan plan)
    {
        var theme = new Theme();
        Apply(theme, plan);
        return theme;
    }
}
