using Xunit;

namespace Gosferano.Godot.ThemeGenerator.Tests;

public class CornersTests
{
    [Fact]
    public void One_radius_reaches_every_corner()
    {
        Assert.Equal(new Corners(6, 6, 6, 6), Corners.All(6));
    }

    [Fact]
    public void A_tab_is_round_above_and_square_where_it_meets_the_page()
    {
        Assert.Equal(new Corners(4, 4, 0, 0), Corners.AtTop(4));
        Assert.Equal(new Corners(0, 0, 4, 4), Corners.AtBottom(4));
    }

    [Fact]
    public void Nothing_is_rounded_by_default()
    {
        Assert.Equal(Corners.None, default(Corners));
        Assert.Equal(Corners.None, new FlatStyle().CornerRadius);
    }
}
