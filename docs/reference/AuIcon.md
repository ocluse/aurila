[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuIcon.cs)

# AuIcon

Render the contents of a trusted SVG in a 24 × 24 viewBox.

`Aurila.Components.Controls.AuIcon`

```razor
<AuIcon Content="@Check" Size="@(1.25.Rem())" Color="green" />

@code {
    private const string Check = "<path d='M4 12l5 5L20 6'/>";
}
```

## Rendering and behavior

Empty content emits nothing. Otherwise `svg.au-icon` gets width and height from `Size`, a rounded stroke (default 2px, `currentColor`), and no fill unless requested. A painter can change attributes. Pass only trusted inner markup because `Content` becomes a `MarkupString`. Put a name on the enclosing action for icon-only buttons.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Content` | `string?` | — | **Editor required.** Trusted inner SVG markup. |
| `Painter` | `IIconPainter?` | — | Overrides the provider's icon painter for this SVG. |
| `Color` | `string?` | — | Foreground CSS color. |
| `Size` | `CssLength` | `24px` | Both width and height. |
| `StrokeWidth` | `double?` | — | Thickness in stroke units. Falls back to 2. |
| `SizeUnit` | `CssUnit` | `CssUnit.Pixels` | The renderer uses the unit in `Size`. |
| `StrokeWidthUnit` | `CssUnit` | `CssUnit.Pixels` | Unit applied to the numeric stroke thickness. |
| `Fill` | `bool` | `false` | Omit the default `fill="none"` so SVG fill can apply. |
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
| `Appearance` | `IAppearance<AuIcon>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
