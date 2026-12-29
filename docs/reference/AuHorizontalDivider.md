[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuHorizontalDivider.cs)

# AuHorizontalDivider

Separate sections with a horizontal rule.

`Aurila.Components.Controls.AuHorizontalDivider`

```razor
<AuHorizontalDivider Width="2" MarginVertical="12" Color="#aaa" />
```

## Rendering and behavior

`hr.au-horizontal-divider`. `Width` sets `border-top-width`, so use `Style="width: 50%"` to shorten the rule. `Color` sets `border-color`.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Color` | `string?` | — | Foreground CSS color. |
| `Width` | `CssLength?` | — | Thickness of the top border. |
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
| `Appearance` | `IAppearance<AuHorizontalDivider>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
