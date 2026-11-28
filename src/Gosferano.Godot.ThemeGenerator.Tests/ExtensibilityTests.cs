using Godot;
using Xunit;

namespace Gosferano.Godot.ThemeGenerator.Tests;

/// <summary>
/// That a consuming project can reach a style box property this library has never heard of
/// </summary>
/// <remarks>
/// The recipes map every property their box stores today, which is exactly as durable as the Godot
/// release they were written against. These assertions are the guarantee that the next one does not
/// have to be waited for: they fail if a recipe is sealed, or if <see cref="StyleRecipe.Realise"/>
/// stops being overridable, which are the two ways the hatch closes by accident.
/// </remarks>
public class ExtensibilityTests
{
    /// <summary>A property Godot might add, standing in for one it has</summary>
    private record GlowStyle : FlatStyle
    {
        public int Glow { get; init; }

        public override StyleBox Realise() => base.Realise();
    }

    /// <summary>A style box Godot does not have, which is a recipe of its own rather than a derived one</summary>
    private record CustomStyle : StyleRecipe
    {
        public string Pattern { get; init; } = "";

        public override StyleBox Realise() => throw new NotSupportedException("needs the engine");
    }

    [Fact]
    public void A_derived_recipe_keeps_what_it_did_not_restate()
    {
        var glowing = new GlowStyle
        {
            Fill = new Color(1, 0, 0),
            BorderWidth = Edges.All(2),
            Glow = 4,
        };

        Assert.Equal(Edges.All(2), glowing.BorderWidth);
        Assert.Equal(4, glowing.Glow);
    }

    [Fact]
    public void A_derived_recipe_is_still_a_value()
    {
        // The composer caches on this, so a derived recipe that lost it would cost two slots their
        // shared sub-resource without anything failing.
        var one = new GlowStyle { Fill = new Color(1, 0, 0), Glow = 4 };
        var same = one with { };
        var other = one with { Glow = 5 };

        Assert.Equal(one, same);
        Assert.Equal(one.GetHashCode(), same.GetHashCode());
        Assert.NotEqual(one, other);
    }

    [Fact]
    public void A_derived_recipe_is_not_its_base_carrying_the_same_values()
    {
        StyleRecipe glowing = new GlowStyle { Fill = new Color(1, 0, 0) };
        StyleRecipe flat = new FlatStyle { Fill = new Color(1, 0, 0) };

        Assert.NotEqual(glowing, flat);
    }

    [Fact]
    public void A_recipe_of_a_kind_the_library_does_not_know_is_still_a_recipe()
    {
        StyleRecipe custom = new CustomStyle { Pattern = "herringbone" };

        Assert.Equal(custom, new CustomStyle { Pattern = "herringbone" });
        Assert.NotEqual<StyleRecipe>(custom, new CustomStyle { Pattern = "basketweave" });
    }

    [Fact]
    public void A_font_recipe_is_open_on_the_same_terms()
    {
        var varied = new VariedFont
        {
            Of = new FontResource { ResourcePath = "res://font.ttf" },
            Embolden = 0.6f,
        };

        Assert.Equal(varied, varied with { });
        Assert.NotEqual(varied, varied with { Embolden = 0.3f });
    }
}
