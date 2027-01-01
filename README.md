# Theme Generator for Godot

[![NuGet](https://img.shields.io/nuget/v/Gosferano.Godot.ThemeGenerator)](https://www.nuget.org/packages/Gosferano.Godot.ThemeGenerator)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Gosferano.Godot.ThemeGenerator)](https://www.nuget.org/packages/Gosferano.Godot.ThemeGenerator)
[![GitHub](https://img.shields.io/github/license/gosferano/godot-theme-generator.svg)](https://github.com/gosferano/godot-theme-generator/blob/main/LICENSE)

Write a Godot 4 theme in C# as tokens and a definition, generate the `.tres` from it, and fail a check when the generated one stops matching its source.

A theme resource can hold a value but not the expression behind it. There are no variables in it, no way to derive one style box from another, and no way to say that two themes are the same theme in different colours — so a palette ends up written out once per slot, and changing it means finding every copy.

## Features

- ✅ **A Value Named Once** - A colour reaches every item that shares it from one place, however many that is
- ✅ **Styles Derived from Styles** - `normal with { Fill = brighter }` is a hover state that cannot drift from what it came from
- ✅ **Modes as Data** - The same definition against a second set of tokens; two modes cannot disagree about which slots exist
- ✅ **Colour Ramps** - Name a colour by its position, and re-colour an interface by handing over a different ramp
- ✅ **Testable Without Godot** - Composition produces plain data, so a theme can be asserted on in ordinary xUnit
- ✅ **Staleness Check** - Rebuild in memory, diff against the committed `.tres`, exit non-zero with a list
- ✅ **UIDs Preserved** - Works around `ResourceSaver` dropping every UID when it runs outside the editor
- ✅ **Sub-Resources Shared** - Equal recipes become one style box, so a file holds no duplicates
- ✅ **Minimal Dependencies** - GodotSharp and nothing else

## Installation

### Via NuGet Package Manager
```bash
dotnet add package Gosferano.Godot.ThemeGenerator
```

### Via Package Reference
```xml
<PackageReference Include="Gosferano.Godot.ThemeGenerator" Version="0.3.0" />
```

Version 0.3.0 needs Godot 4.8 and .NET 10. For older Godot 4 versions, use 0.2.0.

Godot loads NuGet dependencies only when the game project has `<EnableDynamicLoading>true</EnableDynamicLoading>`, which the default Godot project template includes.

## Quick Start

### 1. Describe What Your Theme Is Made Of

Tokens are yours — the library never names a colour. A ramp plus whatever else the look is a function of:

```csharp
public sealed record Tokens
{
    public required ColourRamp Ramp { get; init; }
    public required Color Accent { get; init; }
    public required int BodySize { get; init; }

    public Color Surface => Ramp[6];
    public Color Border => Ramp[7];
    public Color Text => Ramp[11];
}
```

### 2. Write the Theme Once

```csharp
public sealed class MyTheme : IThemeDefinition<Tokens>
{
    public void Compose(ThemeDraft draft, Tokens tokens)
    {
        var normal = new FlatStyle
        {
            Fill = tokens.Surface,
            Border = tokens.Border,
            BorderWidth = Edges.All(2),
            Padding = Edges.Symmetric(8, 4),
        };

        draft
            .DefaultFont("res://fonts/body.ttf", tokens.BodySize)
            .On("Button", "OptionButton")
                .Colour(tokens.Text, "font_color", "font_hover_color", "font_focus_color")
                .Style(normal, "normal")
                .Style(normal with { Fill = tokens.Ramp[7] }, "hover", "hover_pressed")
            .Variation("HeaderLarge", of: "Label")
                .FontSize(tokens.BodySize + 11);
    }
}
```

`On` fans a value out across every item name and every type that shares it. `Variation` names what a variation inherits, so it states only its difference — a variation with no base inherits nothing and has to restate everything the control already had.

### 3. Generate It

```csharp
var generator = new ThemeGenerator<Tokens>(new MyTheme(), Tokens.Dusk, "res://ui/theme.tres");

Error error = generator.Write();              // rewrite the resource
IReadOnlyList<string> drift = generator.Differences();   // what no longer matches
```

Run it from a `MainLoop` script so no autoloads come with it:

```bash
godot --headless --script res://addons/yourgame/ThemeCli.cs
godot --headless --script res://addons/yourgame/ThemeCli.cs -- --check
```

## Usage Examples

### A Second Mode

A mode is a token value, not a second file:

```csharp
ThemeTokens light = dusk with { Ramp = dusk.Ramp.Reversed() };

new ThemeGenerator<Tokens>(new MyTheme(), light, "res://ui/theme_light.tres").Write();
```

Because both modes run the same `Compose`, neither can be missing a slot the other has.

### Padding That Is Unset Rather Than Zero

A style box's content margins default to -1, which means "derive from the border", and that is a different thing from zero. `Padding` is nullable to keep the distinction:

```csharp
new FlatStyle { Fill = ring, BorderWidth = Edges.All(2) }               // derives its padding
new FlatStyle { Fill = panel, Padding = Edges.None }                    // states there is none
```

### Bold Without a Second File

A family that ships one weight still has a heading in it. `VariedFont` thickens the face already loaded, so the second file is a choice rather than the price of a heading — and where a real bold is shipped, it is a `FontResource` and nothing that reads a font can tell the difference.

```csharp
var body = new FontResource { ResourcePath = "res://fonts/body.ttf" };

draft
    .DefaultFont(body, tokens.BodySize)
    .Variation("HeaderLarge", of: "Label")
        .Font(new VariedFont { Of = body, Embolden = 0.6f })
        .FontSize(tokens.BodySize + 11);
```

### Reaching a Property This Library Has Not Heard Of

The recipes map every property their style box stores, which is exactly as durable as the Godot release they were written against. They are open so that the next one does not have to be waited for: derive, override `Realise`, and call `base.Realise()` for everything that has not changed.

```csharp
public record GlowStyle : FlatStyle
{
    public int Glow { get; init; }

    public override StyleBox Realise()
    {
        var box = (StyleBoxFlat)base.Realise();
        box.GlowSize = Glow;
        return box;
    }
}
```

A style box Godot does not have at all — one drawing a gradient through its own `_Draw` — is a `StyleRecipe` of its own rather than a derived one. Either way the composer and the writer ask a recipe for nothing but its box, so a type they have never seen flows through both untouched, and the staleness check describes it through the engine's own serialiser rather than a list of property names that would not know it.

Derive rather than hanging an `Action<StyleBox>` on the record. A delegate compares by reference, and recipe equality is what lets two slots given equal recipes share one sub-resource instead of carrying a copy each.

### Sounds

Godot 4.8 keeps interface sounds in the theme, so they are set like everything else:

```csharp
draft
    .On("Button", "OptionButton")
        .Sound("res://sounds/move.wav", "focus_sound")
        .Sound("res://sounds/press.wav", "pressed_sound")
    .On("HSlider")
        .Sound("res://sounds/move.wav", "value_changed_sound");
```

Godot plays them only when the player causes them. Focus moved from code with `GrabFocus()` is silent. The `audio/buses/gui_theme_bus` project setting chooses the bus they play on.

### Only Set What the Engine Does Not Already Provide

Godot's default theme supplies checkbox, radio and arrow icons. A theme that sets its own copies of them carries a sub-resource each for no change on screen. Set an icon when it is yours.

## API Reference

### Composition

| Type | What it is |
| --- | --- |
| `IThemeDefinition<TTokens>` | Your theme, written once, contravariant over the tokens it reads |
| `ThemeDraft` | Collects a plan: `DefaultFont`, `On`, `Variation` |
| `TypeScope` | What a run of assignments applies to: `Colour`, `Constant`, `Font`, `FontSize`, `Icon`, `Sound`, `Style` |
| `ThemePlan` | The composed theme as plain data, before any of it is a Godot object |

### Values

| Type | What it is |
| --- | --- |
| `ColourRamp` | Ordered stops, clamped indexing, `Reversed()` |
| `Edges` | Four lengths: `All`, `Symmetric`, `AtTop`, `AtBottom`, `None` |
| `Corners` | Four radii: `All`, `AtTop`, `AtBottom`, `None` |
| `FlatStyle`, `LineStyle`, `TextureStyle`, `EmptyStyle` | Godot's four style boxes as records, so one derives from another with `with` |
| `FontResource`, `VariedFont` | A font file, and that file asked to draw itself bolder or leaning |

### Generation

| Type | What it is |
| --- | --- |
| `ThemeGenerator<TTokens>` | A definition, its tokens and a path: `Write()` and `Differences()` |
| `ThemeComposer` | `Plan` without the engine, `Build` and `Apply` with it |
| `ThemeResourceWriter` | Saves and restores the UIDs Godot's saver drops outside the editor |
| `ThemeComparison` | Where two themes disagree, item by item |

## Best Practices

### Let the Default Font Size Do Its Job

A theme's `DefaultFontSize` reaches every type that does not state its own. Stating it per type creates somewhere for the two to disagree and nothing else.

### Give Every Variation a Base

A variation with no `base_type` inherits nothing, so each one restates the colour, the outline and the spacing of the control it is put on. Naming the base leaves only the difference.

### Treat the Generated Resource as a Build Artifact

It is still a file in the editor, and the theme panel will happily edit it. Check it in, regenerate it in CI or before a push, and let `Differences()` fail loudly rather than letting the interface quietly stop matching its source.

### Keep Realisation Out of Your Composition

`Compose` should not load resources or construct style boxes. Everything it produces is plain data, which is what lets the whole theme be unit tested without Godot running.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

Built with ❤️ for the Godot community.

## Support

- 🐛 [Report Issues](https://github.com/gosferano/godot-theme-generator/issues)
- 💬 [Discussions](https://github.com/gosferano/godot-theme-generator/discussions)
- ☕ [Sponsor the Project](https://ko-fi.com/gosferano)
- ⭐ Star the Repository
