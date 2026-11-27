using Gosferano.Godot.ThemeGenerator;
using Xunit;

namespace Gosferano.Godot.ThemeGenerator.Tests;

public class EdgesTests
{
    [Fact]
    public void All_sets_every_side()
    {
        Assert.Equal(new Edges(3, 3, 3, 3), Edges.All(3));
    }

    [Fact]
    public void Symmetric_sets_across_and_down_separately()
    {
        Assert.Equal(new Edges(8, 4, 8, 4), Edges.Symmetric(8, 4));
    }

    [Fact]
    public void AtBottom_leaves_the_other_three_at_nothing()
    {
        Assert.Equal(new Edges(0, 0, 0, 2), Edges.AtBottom(2));
    }

    [Fact]
    public void None_is_not_the_same_as_unset()
    {
        // The distinction a FlatStyle relies on: Padding = null leaves Godot's -1, which means "derive
        // from the border", while Edges.None says there is no padding.
        var padded = new FlatStyle { Padding = Edges.None };
        var unpadded = new FlatStyle();

        Assert.NotEqual(padded, unpadded);
        Assert.Null(unpadded.Padding);
    }
}
