[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuText.cs)

# AuText

Render text with reusable typography and optional line clamping.

`Aurila.Components.Controls.AuText`

```razor
@using Aurila.Design.TextStyles

<AuText TextStyle="_heading" MaxLines="2">Reading list</AuText>

@code {
    private readonly TextStyle _heading = new() { ElementName = "h2", FontSize = 24 };
}
```

## Rendering and behavior

`au-text` goes on `TextStyle.ElementName` or a `div`. Choose `span` for inline text and a heading for section structure. The text style can add its own classes and styles. Explicit typography parameters can override them. `MaxLines` sets display, orientation, clamp and overflow together. The full text remains in the DOM.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `TextStyle` | `ITextStyle?` | — | Typography, element name and class/style builders. |
| `Color` | `string?` | — | Foreground CSS color. |
| `FontFamily` | `string?` | — | CSS font family stack. |
| `FontSize` | `CssLength?` | — | Text size. |
| `Align` | `TextAlign?` | — | Text alignment inside the element. |
| `FontWeight` | `FontWeight?` | — | Numeric CSS font weight from the enum. |
| `Decoration` | `TextDecoration?` | — | Underline, overline, line-through, blink or none. |
| `TextTransform` | `TextTransform?` | — | Capitalization or case transform. |
| `MaxLines` | `int?` | — | Clamp longer text using WebKit box line clamping. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |
| `Padding`, `PaddingHorizontal`, `PaddingVertical`, `PaddingTop`, `PaddingBottom`, `PaddingRight`, `PaddingLeft` | `CssLength?` | — | Inside spacing. A side overrides its axis, which overrides the all-sides value. |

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
| `Appearance` | `IAppearance<AuText>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
