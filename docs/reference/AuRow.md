[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuRow.cs)

# AuRow

Arrange children horizontally with optional wrapping.

`Aurila.Components.Layout.AuRow`

```razor
<AuRow Gap="8" Wrap="true" VerticalAlignment="Alignment.Center"
       HorizontalArrangement="Arrangement.SpaceBetween">
    <AuText>Downloads</AuText>
    <AuButton>Start</AuButton>
</AuRow>
```

## Rendering and behavior

`au-row` is a flex row. `Wrap` emits `flex-wrap: wrap`. Horizontal arrangement distributes items along each line. Vertical alignment positions children within a line. `WrapVerticalArrangement` distributes lines when there is spare height. See [alignment and sizing](../layout-and-buttons.md).

A passive `div` becomes `au-interactive-container` when clickable. Resolved enabled links use `a`. Other interactive containers get `role="button"` or `role="link"` and `tabindex="0"`. Disabled ones get `aria-disabled="true"` and `tabindex="-1"`. JavaScript handles Enter and button Space.

`To` or `Clicked` activates a container. Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Wrap` | `bool` | `false` | Allow flex children to flow onto additional lines. |
| `HorizontalArrangement` | `IHorizontalArrangement?` | — | Distribution along the horizontal axis. |
| `WrapVerticalArrangement` | `IVerticalArrangement?` | — | Distribution of wrapped rows. |
| `VerticalAlignment` | `IVerticalAlignment?` | — | Vertical placement of items. |
| `Gap` | `CssLength?` | — | Spacing between children or tracks. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |
| `Padding`, `PaddingHorizontal`, `PaddingVertical`, `PaddingTop`, `PaddingBottom`, `PaddingRight`, `PaddingLeft` | `CssLength?` | — | Inside spacing. A side overrides its axis, which overrides the all-sides value. |

### From [AuInteractiveLayoutBase](bases.md#auinteractivelayoutbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |

### From [AuInteractionBase](bases.md#auinteractionbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `To` | `NavTarget` | `empty` | Page target or literal URL. Resolved by the cascading navigator. |
| `Replace` | `bool` | `false` | Replace the current entry on an ordinary internal activation. |
| `State` | `object?` | — | Optional navigation payload. A matching destination state property is required. |
| `GetState` | `Func<object?>?` | — | Called at navigation time after `Clicked`. Takes precedence over `State`. |
| `Clicked` | `EventCallback<MouseEventArgs>` | — | Mouse activation, awaited before internal navigation. |
| `StopPropagation` | `bool` | `false` | Stop the Blazor click from bubbling to an ancestor handler. |
| `Disabled` | `bool` | `false` | Disable interaction. See the rendering notes for the affected element. |
| `Target` | `string?` | — | Anchor browsing context such as `_blank`. |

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
| `Appearance` | `IAppearance<AuRow>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
