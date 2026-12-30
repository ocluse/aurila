[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuAlertBox.cs)

# AuAlertBox

Place a short message alongside a graphic.

`Aurila.Components.Layout.AuAlertBox`

```razor
<AuAlertBox>
    <Icon>!</Icon>
    <ChildContent>Offline. Changes are saved locally.</ChildContent>
</AuAlertBox>
```

## Rendering and behavior

`div.au-alertbox` contains `au-alertbox__icon` and `au-alertbox__content` regions. Supply the appearance for severity. Add an appropriate live region when the message needs to be announced.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Icon` | `RenderFragment?` | — | **Editor required.** Leading graphic. |
| `ChildContent` | `RenderFragment?` | — | **Editor required.** Content rendered inside the component. |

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
| `Appearance` | `IAppearance<AuAlertBox>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
