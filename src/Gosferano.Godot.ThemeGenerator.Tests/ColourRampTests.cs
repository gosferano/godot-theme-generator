using Godot;
using Xunit;

namespace Gosferano.Godot.ThemeGenerator.Tests;

public class ColourRampTests
{
    private static readonly ColourRamp Ramp =
        new()
        {
            Stops = [new Color(0.1f, 0.1f, 0.1f), new Color(0.5f, 0.5f, 0.5f), new Color(0.9f, 0.9f, 0.9f)],
        };

    [Fact]
    public void Indexes_from_the_darkest_stop()
    {
        Assert.Equal(new Color(0.1f, 0.1f, 0.1f), Ramp[0]);
        Assert.Equal(new Color(0.9f, 0.9f, 0.9f), Ramp[2]);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(99)]
    public void Clamps_rather_than_throwing(int stop)
    {
        // A definition reaching past a shorter ramp should flatten, not fail to start.
        Color colour = Ramp[stop];

        Assert.True(colour == Ramp[0] || colour == Ramp[Ramp.Count - 1]);
    }

    [Fact]
    public void Reversed_turns_the_ramp_over_without_touching_the_roles()
    {
        ColourRamp light = Ramp.Reversed();

        Assert.Equal(Ramp[2], light[0]);
        Assert.Equal(Ramp[0], light[2]);
        Assert.Equal(Ramp.Count, light.Count);
    }

    [Fact]
    public void Reversing_leaves_the_original_alone()
    {
        ColourRamp before = Ramp;
        _ = Ramp.Reversed();

        Assert.Equal(new Color(0.1f, 0.1f, 0.1f), before[0]);
    }
}
