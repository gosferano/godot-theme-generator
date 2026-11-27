using Godot;
using Xunit;

namespace Gosferano.Godot.ThemeGenerator.Tests;

/// <summary>
/// What a mode actually costs: the same definition, a second token value.
/// </summary>
public class ThemeDefinitionTests
{
    private sealed record Tokens(ColourRamp Ramp, int BodySize);

    private sealed class Definition : IThemeDefinition<Tokens>
    {
        public void Compose(ThemeDraft draft, Tokens tokens)
        {
            draft.DefaultFont("res://font.ttf", tokens.BodySize);
            draft.On("Button").Colour(tokens.Ramp[3], "font_color").Style(new FlatStyle { Fill = tokens.Ramp[1] }, "normal");
            draft.Variation("HeaderLarge", of: "Label").FontSize(tokens.BodySize + 11);
        }
    }

    // Four stops, deliberately: the middle of a three-stop ramp is its own mirror, so reversing it would
    // leave the style this asserts on unchanged and the test would pass for the wrong reason.
    private static readonly ColourRamp Dark =
        new()
        {
            Stops =
            [
                new Color(0.1f, 0.1f, 0.1f),
                new Color(0.3f, 0.3f, 0.3f),
                new Color(0.6f, 0.6f, 0.6f),
                new Color(0.9f, 0.9f, 0.9f),
            ],
        };

    [Fact]
    public void The_same_definition_composes_against_either_ramp()
    {
        ThemePlan dark = ThemeComposer.Plan(new Definition(), new Tokens(Dark, 14));
        ThemePlan light = ThemeComposer.Plan(new Definition(), new Tokens(Dark.Reversed(), 14));

        // Same slots on both sides — which is the thing two hand-written resources cannot promise.
        Assert.Equal(dark.Colours.Keys.Order(), light.Colours.Keys.Order());
        Assert.Equal(dark.Styles.Keys.Order(), light.Styles.Keys.Order());
        Assert.Equal(dark.VariationBases, light.VariationBases);

        // And a different colour in them.
        Assert.NotEqual(dark.Styles[new ThemeItem("Button", "normal")], light.Styles[new ThemeItem("Button", "normal")]);
    }

    [Fact]
    public void A_size_token_moves_everything_derived_from_it()
    {
        ThemePlan small = ThemeComposer.Plan(new Definition(), new Tokens(Dark, 14));
        ThemePlan large = ThemeComposer.Plan(new Definition(), new Tokens(Dark, 16));

        Assert.Equal(14, small.DefaultFontSize);
        Assert.Equal(25, small.FontSizes[new ThemeItem("HeaderLarge", "font_size")]);
        Assert.Equal(16, large.DefaultFontSize);
        Assert.Equal(27, large.FontSizes[new ThemeItem("HeaderLarge", "font_size")]);
    }
}
