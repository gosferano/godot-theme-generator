using Godot;

namespace Gosferano.Godot.ThemeGenerator;

/// <summary>
/// Saves a theme to a <c>.tres</c>, keeping the UIDs Godot's own saver drops
/// </summary>
/// <remarks>
/// <para>
/// <c>ResourceSaver</c> writes a <c>uid="uid://…"</c> only for a path its own <c>GetResourceIdForPath</c>
/// resolves, and outside the editor — in a <c>--script</c> run, which is where a generator belongs — that
/// returns -1 for every path, although <c>ResourceLoader.GetResourceUid</c> answers correctly for the
/// same ones and the UID cache holds them.
/// </para>
/// <para>
/// Left alone, a theme written from the command line loses its own UID and the UID of every resource it
/// references. That matters because scenes reference a theme by UID, so the next time one is opened the
/// editor resolves by path instead and rewrites the scene. The values here are read from the engine
/// rather than remembered, so this restores what was there and cannot invent a UID belonging to
/// something else.
/// </para>
/// </remarks>
public static class ThemeResourceWriter
{
    public static Error Write(Theme theme, string resourcePath)
    {
        // Read before writing: once the file has been saved without its UID there is nothing left to read
        // it back from.
        long uid = ResourceLoader.GetResourceUid(resourcePath);

        Error error = ResourceSaver.Save(theme, resourcePath);

        return error != Error.Ok ? error : RestoreUids(resourcePath, uid);
    }

    private static Error RestoreUids(string resourcePath, long resourceUid)
    {
        // Fully qualified twice over: implicit usings bring System.IO.FileAccess into scope under the same
        // name, and inside this namespace a bare Godot.FileAccess binds to Gosferano.Godot.FileAccess.
        string text = global::Godot.FileAccess.GetFileAsString(resourcePath);

        if (text.Length == 0)
        {
            return global::Godot.FileAccess.GetOpenError();
        }

        string[] lines = text.Split('\n');

        for (var i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line.Contains("uid=\"") || !line.StartsWith('['))
            {
                continue;
            }

            if (line.StartsWith("[gd_resource ") && resourceUid != -1)
            {
                lines[i] = WithUid(line, ResourceUid.IdToText(resourceUid));
                continue;
            }

            if (!line.StartsWith("[ext_resource "))
            {
                continue;
            }

            string referenced = Between(line, "path=\"", "\"");
            long referencedUid = referenced.Length == 0 ? -1 : ResourceLoader.GetResourceUid(referenced);

            if (referencedUid != -1)
            {
                lines[i] = WithUid(line, ResourceUid.IdToText(referencedUid));
            }
        }

        global::Godot.FileAccess? writing = global::Godot.FileAccess.Open(resourcePath, global::Godot.FileAccess.ModeFlags.Write);

        if (writing is null)
        {
            return global::Godot.FileAccess.GetOpenError();
        }

        writing.StoreString(string.Join('\n', lines));
        writing.Close();

        return Error.Ok;
    }

    /// <summary>Put the UID where Godot puts it: after the type and before the path</summary>
    private static string WithUid(string line, string uid)
    {
        int beforePath = line.IndexOf(" path=\"", StringComparison.Ordinal);

        return beforePath < 0 ? line.TrimEnd(']') + $" uid=\"{uid}\"]" : line[..beforePath] + $" uid=\"{uid}\"" + line[beforePath..];
    }

    private static string Between(string line, string opening, string closing)
    {
        int start = line.IndexOf(opening, StringComparison.Ordinal);

        if (start < 0)
        {
            return "";
        }

        start += opening.Length;
        int end = line.IndexOf(closing, start, StringComparison.Ordinal);

        return end < 0 ? "" : line[start..end];
    }
}
