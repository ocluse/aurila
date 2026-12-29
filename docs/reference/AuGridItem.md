[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuGridItem.cs)

# AuGridItem

Place content on particular lines or across several cells.

`Aurila.Components.Layout.AuGridItem`

```razor
<AuGrid ColumnDefinitions="1fr 1fr">
    <AuGridItem FullWidth="true">Order</AuGridItem>
    <AuGridItem Column="2" Row="2">Total</AuGridItem>
</AuGrid>
```

## Rendering and behavior

`au-grid-item` participates as a grid child. For each axis the full flag wins (`1 / -1`), then raw CSS, then the numeric start and span. A span alone gives `span N`. Start alone sets the start line. Use matching column and row values on two items to overlay them.

A passive `div` becomes `au-interactive-container` when clickable. Resolved enabled links use `a`. Other interactive containers get `role="button"` or `role="link"` and `tabindex="0"`. Disabled ones get `aria-disabled="true"` and `tabindex="-1"`. JavaScript handles Enter and button Space.

`To` or `Clicked` activates a container. Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `FullWidth` | `bool` | `false` | Span all parent columns. |
| `FullHeight` | `bool` | `false` | Span all parent rows. |
| `GridColumn` | `string?` | — | Explicit CSS grid-column expression. |
| `GridRow` | `string?` | — | Explicit CSS grid-row expression. |
| `Column` | `int?` | — | Starting column line, normally one-based. |
| `ColumnSpan` | `int?` | — | Number of columns to span. |
| `Row` | `int?` | — | Starting row line, normally one-based. |
| `RowSpan` | `int?` | — | Number of rows to span. |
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
| `Appearance` | `IAppearance<AuGridItem>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
