namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// A theme written once and evaluated against whatever tokens it is handed
/// </summary>
/// <remarks>
/// <para>
/// Contravariant over the tokens, so a definition written against an interface reading only what it needs
/// — a palette, say — accepts any token set that provides it.
/// </para>
/// <para>
/// This is where a mode comes from. Compose the same definition with a second token value and the result
/// is a second theme that cannot be missing a slot the first one has, because there is only one list of
/// slots and it is this method. Two hand-written theme resources can never promise each other that.
/// </para>
/// </remarks>
/// <typeparam name="TTokens">Whatever the theme is a function of: colours, sizes, metrics, all of it</typeparam>
public interface IThemeDefinition<in TTokens>
{
    void Compose(ThemeDraft draft, TTokens tokens);
}
