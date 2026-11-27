using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// Says where two themes disagree, item by item
/// </summary>
/// <remarks>
/// What a staleness check is made of. A generated resource is a build artifact that someone will
/// eventually edit by hand or leave behind after changing a token, and neither shows up on its own: the
/// interface simply stops matching its source. Comparing a fresh build against the committed file turns
/// that into a failure with a list.
/// </remarks>
public static class ThemeComparison
{
    public static IReadOnlyList<string> Differences(Theme expected, Theme actual)
    {
        List<string> differences = [];

        if (expected.DefaultFontSize != actual.DefaultFontSize)
        {
            differences.Add($"default_font_size: {actual.DefaultFontSize}, expected {expected.DefaultFontSize}");
        }

        if (expected.DefaultFont?.ResourcePath != actual.DefaultFont?.ResourcePath)
        {
            differences.Add($"default_font: {actual.DefaultFont?.ResourcePath}, expected {expected.DefaultFont?.ResourcePath}");
        }

        foreach (string type in Union(expected.GetTypeList(), actual.GetTypeList()))
        {
            if (expected.GetTypeVariationBase(type) != actual.GetTypeVariationBase(type))
            {
                differences.Add($"{type}/base_type: '{actual.GetTypeVariationBase(type)}', expected '{expected.GetTypeVariationBase(type)}'");
            }

            Compare(differences, type, "colors", expected.GetColorList(type), actual.GetColorList(type),
                item => expected.HasColor(item, type) ? Describe(expected.GetColor(item, type)) : "absent",
                item => actual.HasColor(item, type) ? Describe(actual.GetColor(item, type)) : "absent");

            Compare(differences, type, "constants", expected.GetConstantList(type), actual.GetConstantList(type),
                item => expected.HasConstant(item, type) ? expected.GetConstant(item, type).ToString() : "absent",
                item => actual.HasConstant(item, type) ? actual.GetConstant(item, type).ToString() : "absent");

            Compare(differences, type, "font_sizes", expected.GetFontSizeList(type), actual.GetFontSizeList(type),
                item => expected.HasFontSize(item, type) ? expected.GetFontSize(item, type).ToString() : "absent",
                item => actual.HasFontSize(item, type) ? actual.GetFontSize(item, type).ToString() : "absent");

            Compare(differences, type, "icons", expected.GetIconList(type), actual.GetIconList(type),
                item => expected.HasIcon(item, type) ? expected.GetIcon(item, type).ResourcePath : "absent",
                item => actual.HasIcon(item, type) ? actual.GetIcon(item, type).ResourcePath : "absent");

            Compare(differences, type, "styles", expected.GetStyleboxList(type), actual.GetStyleboxList(type),
                item => Describe(expected.HasStylebox(item, type) ? expected.GetStylebox(item, type) : null),
                item => Describe(actual.HasStylebox(item, type) ? actual.GetStylebox(item, type) : null));
        }

        return differences;
    }

    private static void Compare(
        List<string> differences,
        string type,
        string dataType,
        string[] expected,
        string[] actual,
        Func<string, string> readExpected,
        Func<string, string> readActual
    )
    {
        foreach (string item in Union(expected, actual))
        {
            string want = readExpected(item);
            string have = readActual(item);

            if (want != have)
            {
                differences.Add($"{type}/{dataType}/{item}: {have}, expected {want}");
            }
        }
    }

    private static IEnumerable<string> Union(string[] left, string[] right) => left.Union(right).Order();

    private static string Describe(Color colour) =>
        $"({colour.R:0.######},{colour.G:0.######},{colour.B:0.######},{colour.A:0.######})";

    /// <summary>
    /// A style box as the fields that decide how it draws, because two boxes that look the same are still
    /// two objects
    /// </summary>
    private static string Describe(StyleBox? box) =>
        box switch
        {
            null => "absent",
            StyleBoxFlat flat =>
                $"flat fill={Describe(flat.BgColor)} border={Describe(flat.BorderColor)} "
                + $"width=({flat.BorderWidthLeft},{flat.BorderWidthTop},{flat.BorderWidthRight},{flat.BorderWidthBottom}) "
                + $"centre={flat.DrawCenter} radius={flat.CornerRadiusTopLeft} detail={flat.CornerDetail} "
                + $"padding=({flat.ContentMarginLeft},{flat.ContentMarginTop},{flat.ContentMarginRight},{flat.ContentMarginBottom}) "
                + $"expand=({flat.ExpandMarginLeft},{flat.ExpandMarginTop},{flat.ExpandMarginRight},{flat.ExpandMarginBottom}) "
                + $"antialiased={flat.AntiAliasing}",
            StyleBoxLine line =>
                $"line colour={Describe(line.Color)} thickness={line.Thickness} vertical={line.Vertical} "
                + $"padding=({line.ContentMarginLeft},{line.ContentMarginTop},{line.ContentMarginRight},{line.ContentMarginBottom})",
            StyleBoxEmpty empty =>
                $"empty padding=({empty.ContentMarginLeft},{empty.ContentMarginTop},{empty.ContentMarginRight},{empty.ContentMarginBottom})",
            _ => box.GetType().Name,
        };
}
