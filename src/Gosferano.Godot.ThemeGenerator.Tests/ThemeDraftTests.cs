using Godot;
using Xunit;

namespace Gosferano.Godot.ThemeGenerator.Tests;

public class ThemeDraftTests
{
    private static readonly Color Text = new(0.8f, 0.8f, 0.8f);

    [Fact]
    public void One_colour_reaches_every_item_named()
    {
        ThemePlan plan = new ThemeDraft()
            .On("Button")
            .Colour(Text, "font_color", "font_hover_color", "font_focus_color")
            .Build();

        Assert.Equal(Text, plan.Colours[new ThemeItem("Button", "font_color")]);
        Assert.Equal(Text, plan.Colours[new ThemeItem("Button", "font_hover_color")]);
        Assert.Equal(Text, plan.Colours[new ThemeItem("Button", "font_focus_color")]);
    }

    [Fact]
    public void One_colour_reaches_every_type_named()
    {
        ThemePlan plan = new ThemeDraft().On("Button", "OptionButton", "LineEdit").Colour(Text, "font_color").Build();

        Assert.Equal(3, plan.Colours.Count);
        Assert.All(
            new[] { "Button", "OptionButton", "LineEdit" },
            type => Assert.Equal(Text, plan.Colours[new ThemeItem(type, "font_color")])
        );
    }

    [Fact]
    public void A_later_assignment_wins()
    {
        var overridden = new Color(0.1f, 0.1f, 0.1f);

        ThemePlan plan = new ThemeDraft()
            .On("Button", "OptionButton")
            .Colour(Text, "font_color")
            .On("OptionButton")
            .Colour(overridden, "font_color")
            .Build();

        Assert.Equal(Text, plan.Colours[new ThemeItem("Button", "font_color")]);
        Assert.Equal(overridden, plan.Colours[new ThemeItem("OptionButton", "font_color")]);
    }

    [Fact]
    public void A_font_size_with_no_item_named_is_the_one_every_control_reads()
    {
        ThemePlan plan = new ThemeDraft().On("Label").FontSize(14).Build();

        Assert.Equal(14, plan.FontSizes[new ThemeItem("Label", "font_size")]);
    }

    [Fact]
    public void A_font_size_can_still_name_an_unusual_item()
    {
        ThemePlan plan = new ThemeDraft().On("PopupMenu").FontSize(14, "font_separator_size").Build();

        Assert.Equal(14, plan.FontSizes[new ThemeItem("PopupMenu", "font_separator_size")]);
        Assert.False(plan.FontSizes.ContainsKey(new ThemeItem("PopupMenu", "font_size")));
    }

    [Fact]
    public void A_variation_records_what_it_inherits_from()
    {
        ThemePlan plan = new ThemeDraft().Variation("HeaderLarge", of: "Label").FontSize(25).Build();

        Assert.Equal("Label", plan.VariationBases["HeaderLarge"]);
        Assert.Equal(25, plan.FontSizes[new ThemeItem("HeaderLarge", "font_size")]);

        // And nothing else: the point of naming a base is that the rest is not restated.
        Assert.Empty(plan.Colours);
    }

    [Fact]
    public void The_default_font_is_stated_once_rather_than_per_type()
    {
        ThemePlan plan = new ThemeDraft().DefaultFont("res://font.ttf", 14).Build();

        Assert.Equal(new FontResource { ResourcePath = "res://font.ttf" }, plan.DefaultFont);
        Assert.Equal(14, plan.DefaultFontSize);
        Assert.Empty(plan.FontSizes);
    }

    [Fact]
    public void Types_lists_everything_mentioned_including_bare_variations()
    {
        ThemePlan plan = new ThemeDraft()
            .On("Button")
            .Colour(Text, "font_color")
            .On("Label")
            .Constant(3, "line_spacing")
            .Variation("ModalScrim", of: "PanelContainer")
            .Build();

        Assert.Equal(["Button", "Label", "ModalScrim"], plan.Types);
    }

    [Fact]
    public void A_style_assigned_to_two_slots_is_one_recipe()
    {
        var hover = new FlatStyle { Fill = Text };

        ThemePlan plan = new ThemeDraft().On("Button").Style(hover, "hover", "hover_pressed").Build();

        Assert.Equal(
            plan.Styles[new ThemeItem("Button", "hover")],
            plan.Styles[new ThemeItem("Button", "hover_pressed")]
        );
    }

    [Fact]
    public void A_font_with_no_item_named_is_the_one_every_control_reads()
    {
        ThemePlan plan = new ThemeDraft().On("Label", "Button").Font("res://bold.ttf").Build();

        Assert.Equal(new FontResource { ResourcePath = "res://bold.ttf" }, plan.Fonts[new ThemeItem("Label", "font")]);
        Assert.Equal(new FontResource { ResourcePath = "res://bold.ttf" }, plan.Fonts[new ThemeItem("Button", "font")]);
    }

    [Fact]
    public void A_heading_is_the_body_face_thickened_rather_than_a_second_file()
    {
        var bold = new VariedFont
        {
            Of = new FontResource { ResourcePath = "res://body.ttf" },
            Embolden = 0.6f,
        };

        ThemePlan plan = new ThemeDraft()
            .DefaultFont("res://body.ttf", 14)
            .Variation("Header", "Label")
            .Font(bold)
            .Build();

        Assert.Equal(bold, plan.Fonts[new ThemeItem("Header", "font")]);
        Assert.Equal(new FontResource { ResourcePath = "res://body.ttf" }, plan.DefaultFont);
    }

    [Fact]
    public void A_type_carrying_only_a_font_is_still_a_type_the_plan_knows()
    {
        ThemePlan plan = new ThemeDraft().On("Label").Font("res://bold.ttf").Build();

        Assert.Equal(["Label"], plan.Types);
    }

    [Fact]
    public void One_sound_reaches_every_type_and_item_named()
    {
        ThemePlan plan = new ThemeDraft()
            .On("Button", "OptionButton")
            .Sound("res://press.wav", "pressed_sound", "pressed_disabled_sound")
            .Build();

        Assert.Equal(4, plan.Sounds.Count);
        Assert.All(plan.Sounds.Values, path => Assert.Equal("res://press.wav", path));
        Assert.Contains(new ThemeItem("OptionButton", "pressed_disabled_sound"), plan.Sounds.Keys);
    }

    [Fact]
    public void A_type_carrying_only_a_sound_is_still_a_type_the_plan_knows()
    {
        ThemePlan plan = new ThemeDraft().On("HSlider").Sound("res://tick.wav", "value_changed_sound").Build();

        Assert.Equal(["HSlider"], plan.Types);
    }

    [Fact]
    public void An_empty_draft_plans_nothing()
    {
        ThemePlan plan = new ThemeDraft().Build();

        Assert.Empty(plan.Types);
        Assert.Empty(plan.Fonts);
        Assert.Empty(plan.Sounds);
        Assert.Null(plan.DefaultFont);
        Assert.Null(plan.DefaultFontSize);
    }
}
