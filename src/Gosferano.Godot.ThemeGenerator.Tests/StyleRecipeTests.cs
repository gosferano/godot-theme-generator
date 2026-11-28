using Godot;
using Xunit;

namespace Gosferano.Godot.ThemeGenerator.Tests;

public class StyleRecipeTests
{
    private static readonly FlatStyle Normal = new()
    {
        Fill = new Color(0.2f, 0.2f, 0.2f),
        Border = new Color(0.3f, 0.3f, 0.3f),
        BorderWidth = Edges.All(2),
        Padding = Edges.All(4),
    };

    [Fact]
    public void A_derived_style_differs_only_where_it_says_so()
    {
        FlatStyle hover = Normal with { Fill = new Color(0.4f, 0.4f, 0.4f) };

        Assert.Equal(Normal.Border, hover.Border);
        Assert.Equal(Normal.BorderWidth, hover.BorderWidth);
        Assert.Equal(Normal.Padding, hover.Padding);
        Assert.NotEqual(Normal.Fill, hover.Fill);
    }

    [Fact]
    public void Equal_recipes_are_equal_values()
    {
        // What lets the composer give two slots one style box rather than a copy each.
        FlatStyle same = Normal with
        { };

        Assert.Equal(Normal, same);
        Assert.Equal(Normal.GetHashCode(), same.GetHashCode());
    }

    [Fact]
    public void Recipes_of_different_kinds_are_never_equal()
    {
        Assert.NotEqual<StyleRecipe>(
            new EmptyStyle { Padding = Edges.All(4) },
            new FlatStyle { Padding = Edges.All(4) }
        );
    }

    [Fact]
    public void A_line_defaults_to_one_pixel_and_no_padding()
    {
        var line = new LineStyle();

        Assert.Equal(1, line.Thickness);
        Assert.Null(line.Padding);
        Assert.False(line.Vertical);
    }

    [Fact]
    public void A_flat_style_is_opaque_about_what_it_leaves_to_Godot()
    {
        var box = new FlatStyle();

        Assert.Null(box.Padding);
        Assert.Null(box.CornerDetail);
        Assert.Null(box.AntiAliasSize);
        Assert.True(box.DrawCentre);
        Assert.True(box.AntiAliased);
        Assert.Equal(Edges.None, box.BorderWidth);
    }

    [Fact]
    public void A_flat_style_draws_no_shadow_until_it_is_given_a_colour()
    {
        // Size alone would draw a shadow in Godot's own default colour, which is a shadow nobody asked
        // for. The colour is what turns it on, and the two move together.
        var box = new FlatStyle();

        Assert.Null(box.Shadow);
        Assert.Equal(0, box.ShadowSize);
        Assert.Equal(Vector2.Zero, box.ShadowOffset);
        Assert.Equal(Vector2.Zero, box.Skew);
        Assert.False(box.BorderBlend);
    }

    [Fact]
    public void A_line_reaches_a_pixel_past_each_of_its_ends()
    {
        // Godot's own defaults, restated rather than left to chance: a separator that stopped exactly at
        // its ends would be a pixel short at both.
        var line = new LineStyle();

        Assert.Equal(1f, line.GrowBegin);
        Assert.Equal(1f, line.GrowEnd);
    }

    [Fact]
    public void A_texture_style_stretches_the_whole_image_until_it_is_sliced()
    {
        var box = new TextureStyle { TexturePath = "res://frame.png" };

        Assert.Equal(Edges.None, box.TextureMargin);
        Assert.Null(box.Region);
        Assert.Null(box.Padding);
        Assert.True(box.DrawCentre);
        Assert.Equal(new Color(1, 1, 1, 1), box.Modulate);
        Assert.Equal(StyleBoxTexture.AxisStretchMode.Stretch, box.HorizontalStretch);
        Assert.Equal(StyleBoxTexture.AxisStretchMode.Stretch, box.VerticalStretch);
    }
}
