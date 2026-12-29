[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuSpacer.cs)

# AuSpacer

Reserve space or push siblings to opposite ends of a flex layout.

`Aurila.Components.Controls.AuSpacer`

```razor
<AuRow>
    <AuText>Subtotal</AuText>
    <AuSpacer Weight="1" />
    <AuText>42</AuText>
</AuRow>
```

## Rendering and behavior

`div.au-spacer` applies only positive values. Width and height are numeric pixels. Weight emits `flex-grow` and requires available space in a flex parent. For even spacing between every pair, use the parent's `Gap`.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Width` | `double` | `0` | Requested width. |
| `Height` | `double` | `0` | Requested height. |
| `Weight` | `double` | `0` | Positive flex grow factor. |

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
| `Appearance` | `IAppearance<AuSpacer>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
