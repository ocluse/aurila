[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuCircularProgress.cs)

# AuCircularProgress

Show ongoing work or a known completion fraction.

`Aurila.Components.Controls.AuCircularProgress`

```razor
<AuRow Gap="12">
    <AuCircularProgress Size="24" />
    <AuCircularProgress Progress="0.75" TrackColor="#ddd" />
    <AuText>75% uploaded</AuText>
</AuRow>
```

## Rendering and behavior

A `div.au-circular-progress` contains an aria-hidden SVG. Null adds `au-circular-progress--indeterminate` with one animated circle. A value (including zero) adds `au-circular-progress--determinate` and draws track and progress arcs. Provide visible status text or progress semantics on the wrapper. Stroke and gap scale with the viewBox.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Progress` | `double?` | — | Null animates continuously. Numeric progress is clamped to 0–1. |
| `Size` | `CssLength` | `48px` | Both width and height. |
| `StrokeWidth` | `double` | `4` | Stroke thickness. |
| `Color` | `string?` | — | Foreground CSS color. |
| `TrackColor` | `string?` | — | Determinate track color. Falls back to transparent. |
| `GapSize` | `double` | `4` | Gap between determinate arc and track in the 48-unit SVG. |
| `RoundStrokeCap` | `bool` | `true` | Round the ends of determinate arcs. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

### From [AuControlBase](bases.md#aucontrolbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Class` | `string?` | — | Extra root classes appended to the generated classes. |
| `ClassBuilder` | `Action<ClassBuilder>?` | — | Final class callback. Use `AddIf` for conditional classes. |
| `Style` | `string?` | — | Inline CSS declarations merged after modifiers. |
| `StyleBuilder` | `Action<StyleBuilder>?` | — | Final style callback. Adding the same CSS key replaces its value. |
| `AdditionalAttributes` | `IReadOnlyDictionary<string, object>?` | — | Explicit root attribute dictionary. Entries can overwrite generated attributes. |
| `HtmlTitleAttr` | `string?` | — | Root HTML `title` attribute. |
| `HtmlIdAttr` | `string?` | — | Root HTML `id`. Choose a unique value. |
| `Appearance` | `IAppearance<AuCircularProgress>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
