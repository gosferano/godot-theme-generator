using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// A definition, its tokens and the resource they are written to: the whole generator in one object
/// </summary>
/// <remarks>
/// <para>
/// What a project's editor dock and command line both hold, so the two cannot answer differently. Write
/// it, or ask what has drifted.
/// </para>
/// <para>
/// A second mode is a second instance: the same definition, other tokens, another path.
/// </para>
/// </remarks>
public sealed class ThemeGenerator<TTokens>
{
    private readonly IThemeDefinition<TTokens> _definition;
    private readonly TTokens _tokens;

    public ThemeGenerator(IThemeDefinition<TTokens> definition, TTokens tokens, string resourcePath)
    {
        _definition = definition;
        _tokens = tokens;
        ResourcePath = resourcePath;
    }

    public string ResourcePath { get; }

    /// <summary>
    /// Rewrite the resource from the tokens
    /// </summary>
    /// <remarks>
    /// The existing resource is refilled rather than replaced where there is one, so it keeps the UID the
    /// scenes referencing it were written against.
    /// </remarks>
    public Error Write()
    {
        ThemePlan plan = ThemeComposer.Plan(_definition, _tokens);
        var theme = ResourceLoader.Exists(ResourcePath) ? ResourceLoader.Load<Theme>(ResourcePath) : new Theme();

        ThemeComposer.Apply(theme, plan);

        return ThemeResourceWriter.Write(theme, ResourcePath);
    }

    /// <summary>Every item on which the written resource and a fresh build disagree</summary>
    public IReadOnlyList<string> Differences()
    {
        if (!ResourceLoader.Exists(ResourcePath))
        {
            return [$"{ResourcePath} does not exist"];
        }

        var written = ResourceLoader.Load<Theme>(ResourcePath);
        Theme fresh = ThemeComposer.Build(_definition, _tokens);

        return ThemeComparison.Differences(fresh, written);
    }
}
