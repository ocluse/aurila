[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuScrollBox.cs)

# AuScrollBox

Create a scroll viewport and cascade its controller to descendants.

`Aurila.Components.Layout.AuScrollBox`

```razor
<AuButton Clicked="@(() => _box!.ScrollToEndAsync())">Last row</AuButton>
<AuScrollBox @ref="_box" Style="height: 180px">
    @for (int i = 1; i <= 50; i++)
    {
        <AuText>Row @i</AuText>
    }
</AuScrollBox>

@code { private AuScrollBox? _box; }
```

## Rendering and behavior

`div.au-scroll-box` adds `orientation-vertical` or `orientation-horizontal`. Give the viewport a bounded size. `ScrollElement` exposes the DOM reference. `ScrollChanged` is a .NET event on `IScrollController`. See [scrolling](../collections.md) for overloads and boundary handling.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `Orientation` | `ScrollOrientation` | `ScrollOrientation.Vertical` | Scroll axis. |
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
| `Appearance` | `IAppearance<AuScrollBox>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
