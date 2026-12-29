[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuGroupBox.cs)

# AuGroupBox

Group related controls under a visual heading.

`Aurila.Components.Layout.AuGroupBox`

```razor
<AuGroupBox>
    <Header>Delivery</Header>
    <ChildContent><AuCheckBox @bind-Value="_express">Express</AuCheckBox></ChildContent>
</AuGroupBox>

@code { private bool _express; }
```

## Rendering and behavior

Root `div` has no built-in group class. Set `Class` to style it. It contains an optional `div.au-group-box__header` and `div.au-group-box__content`. Use a native `fieldset` and `legend` where semantic grouping is required.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Header` | `RenderFragment?` | — | Optional heading for the group. |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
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
| `Appearance` | `IAppearance<AuGroupBox>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
