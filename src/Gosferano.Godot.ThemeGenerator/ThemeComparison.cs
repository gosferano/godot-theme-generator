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

        if (Describe(expected.DefaultFont) != Describe(actual.DefaultFont))
        {
            differences.Add($"default_font: {Narrow(Describe(expected.DefaultFont), Describe(actual.DefaultFont))}");
        }

        foreach (string type in Union(expected.GetTypeList(), actual.GetTypeList()))
        {
            if (expected.GetTypeVariationBase(type) != actual.GetTypeVariationBase(type))
            {
                differences.Add(
                    $"{type}/base_type: '{actual.GetTypeVariationBase(type)}', expected '{expected.GetTypeVariationBase(type)}'"
                );
            }

            Compare(
                differences,
                type,
                "colors",
                expected.GetColorList(type),
                actual.GetColorList(type),
                item => expected.HasColor(item, type) ? Describe(expected.GetColor(item, type)) : "absent",
                item => actual.HasColor(item, type) ? Describe(actual.GetColor(item, type)) : "absent"
            );

            Compare(
                differences,
                type,
                "constants",
                expected.GetConstantList(type),
                actual.GetConstantList(type),
                item => expected.HasConstant(item, type) ? expected.GetConstant(item, type).ToString() : "absent",
                item => actual.HasConstant(item, type) ? actual.GetConstant(item, type).ToString() : "absent"
            );

            Compare(
                differences,
                type,
                "font_sizes",
                expected.GetFontSizeList(type),
                actual.GetFontSizeList(type),
                item => expected.HasFontSize(item, type) ? expected.GetFontSize(item, type).ToString() : "absent",
                item => actual.HasFontSize(item, type) ? actual.GetFontSize(item, type).ToString() : "absent"
            );

            Compare(
                differences,
                type,
                "fonts",
                expected.GetFontList(type),
                actual.GetFontList(type),
                item => Describe(expected.HasFont(item, type) ? expected.GetFont(item, type) : null),
                item => Describe(actual.HasFont(item, type) ? actual.GetFont(item, type) : null),
                serialised: true
            );

            Compare(
                differences,
                type,
                "icons",
                expected.GetIconList(type),
                actual.GetIconList(type),
                item => expected.HasIcon(item, type) ? expected.GetIcon(item, type).ResourcePath : "absent",
                item => actual.HasIcon(item, type) ? actual.GetIcon(item, type).ResourcePath : "absent"
            );

            Compare(
                differences,
                type,
                "styles",
                expected.GetStyleboxList(type),
                actual.GetStyleboxList(type),
                item => Describe(expected.HasStylebox(item, type) ? expected.GetStylebox(item, type) : null),
                item => Describe(actual.HasStylebox(item, type) ? actual.GetStylebox(item, type) : null),
                serialised: true
            );

            Compare(
                differences,
                type,
                "sounds",
                expected.GetSoundList(type),
                actual.GetSoundList(type),
                item => expected.HasSound(item, type) ? expected.GetSound(item, type).ResourcePath : "absent",
                item => actual.HasSound(item, type) ? actual.GetSound(item, type).ResourcePath : "absent"
            );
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
        Func<string, string> readActual,
        bool serialised = false
    )
    {
        foreach (string item in Union(expected, actual))
        {
            string want = readExpected(item);
            string have = readActual(item);

            if (want == have)
            {
                continue;
            }

            differences.Add(
                $"{type}/{dataType}/{item}: {(serialised ? Narrow(want, have) : $"{have}, expected {want}")}"
            );
        }
    }

    private static IEnumerable<string> Union(string[] left, string[] right) => left.Union(right).Order();

    private static string Describe(Color colour) =>
        $"({colour.R:0.######},{colour.G:0.######},{colour.B:0.######},{colour.A:0.######})";

    /// <summary>
    /// A resource as every property it stores, which is what decides whether two of them draw the same
    /// </summary>
    /// <remarks>
    /// <para>
    /// The engine's own serialiser, which is the one that wrote the file being compared against. Naming
    /// the properties here instead would mean a list that silently falls behind Godot — and the arm that
    /// caught what the list missed would have to answer for a type it has never seen, which it can only
    /// do by reporting two unrelated boxes as identical.
    /// </para>
    /// <para>
    /// A property holding another resource is written as its path, so the same texture loaded twice
    /// compares equal rather than reading as a permanent difference. A resource's own path is not a
    /// stored property, so a box composed in memory and the sub-resource it is being compared against do
    /// not differ merely by where they came from.
    /// </para>
    /// </remarks>
    private static string Describe(Resource? resource) => resource is null ? "absent" : GD.VarToStr(resource);

    /// <summary>
    /// Two descriptions reduced to the properties that actually differ
    /// </summary>
    /// <remarks>
    /// A serialised style box is one long line, and printing both of them to say that one number moved
    /// buries the answer. The split is on the boundary between properties rather than a parse of the
    /// format: a value containing the boundary makes the message coarser, never wrong, and two
    /// descriptions that do not line up fall back to printing both in full — which is what happens when
    /// the two are not even the same kind of thing.
    /// </remarks>
    private static string Narrow(string expected, string actual)
    {
        string[] mine = Properties(expected);
        string[] theirs = Properties(actual);

        if (mine.Length != theirs.Length)
        {
            return $"{actual}, expected {expected}";
        }

        List<string> moved = [];

        for (var i = 0; i < mine.Length; i++)
        {
            if (mine[i] != theirs[i])
            {
                moved.Add(Difference(mine[i], theirs[i]));
            }
        }

        return moved.Count == 0 ? $"{actual}, expected {expected}" : string.Join("; ", moved);
    }

    /// <summary>
    /// The serialised form split at its property boundaries
    /// </summary>
    /// <remarks>
    /// The closing bracket comes off the whole description rather than off the last property, because a
    /// property whose value is a colour or a vector ends in one of its own.
    /// </remarks>
    private static string[] Properties(string description) =>
        (description.EndsWith(')') ? description[..^1] : description).Split(Boundary);

    /// <summary>
    /// One property that moved, named once rather than on both sides of the comparison
    /// </summary>
    /// <remarks>
    /// A property reads <c>shadow_size":4</c>, and the two being compared sit at the same position, so
    /// they are the same property and it only has to be said once. A pair that does not look like that —
    /// the leading segment, which carries the class name — is printed whole.
    /// </remarks>
    private static string Difference(string expected, string actual)
    {
        int afterName = expected.IndexOf(Separator, StringComparison.Ordinal);

        if (afterName <= 0 || !actual.StartsWith(expected[..afterName], StringComparison.Ordinal))
        {
            return $"{actual}, expected {expected}";
        }

        string name = expected[..afterName];

        return $"{name} {actual[(afterName + Separator.Length)..]}, expected {expected[(afterName + Separator.Length)..]}";
    }

    private const string Boundary = ",\"";
    private const string Separator = "\":";
}
