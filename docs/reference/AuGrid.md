[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuGrid.cs)

# AuGrid

Define CSS grid tracks and switch them at viewport widths.

`Aurila.Components.Layout.AuGrid`

```razor
<AuGrid Gap="12" Breakpoints="_wide">
    <AuText>Title</AuText>
    <AuButton>Open</AuButton>
</AuGrid>

@code {
    private readonly GridBreakpoint[] _wide =
        [new(640, null, GridDefinition.Cols("minmax(0, 1fr)", "auto"))];
}
```

## Rendering and behavior

`au-grid` has inline grid display. Without breakpoints, definitions become inline track styles. With breakpoints, a generated `au-grid-…` class and adjacent style block define base and media rules sorted by minimum width. Supply a numeric minimum (use 0 for the smallest range), optionally an inclusive maximum. Later matching rules win. Axis gaps override `Gap`.

`Subgrid` spans all parent columns and uses `grid-template-columns: subgrid` with auto rows. Useful for rows inside [a paged grid](../collections.md).

A passive `div` becomes `au-interactive-container` when clickable. Resolved enabled links use `a`. Other interactive containers get `role="button"` or `role="link"` and `tabindex="0"`. Disabled ones get `aria-disabled="true"` and `tabindex="-1"`. JavaScript handles Enter and button Space.

`To` or `Clicked` activates a container. Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ColumnDefinitions` | `string` | `"1fr"` | CSS column track list. |
| `RowDefinitions` | `string` | `"auto"` | CSS row track list. |
| `Breakpoints` | `IReadOnlyList<GridBreakpoint>?` | — | Responsive overrides. Use non-overlapping ranges. |
| `HorizontalAlignment` | `IHorizontalAlignment?` | — | Horizontal placement of items. |
| `VerticalAlignment` | `IVerticalAlignment?` | — | Vertical placement of items. |
| `HorizontalArrangement` | `IHorizontalArrangement?` | — | Distribution along the horizontal axis. |
| `VerticalArrangement` | `IVerticalArrangement?` | — | Distribution along the vertical axis. |
| `Subgrid` | `bool` | `false` | Share parent grid tracks. |
| `Gap` | `CssLength?` | — | Spacing between children or tracks. |
| `ColumnGap` | `CssLength?` | — | Spacing between columns. |
| `RowGap` | `CssLength?` | — | Spacing between rows. |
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
| `Appearance` | `IAppearance<AuGrid>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
