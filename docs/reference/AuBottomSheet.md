[Reference](README.md) / Modals · [Source](../../Aurila/Components/Modals/AuBottomSheet.cs)

# AuBottomSheet

Present a draggable action surface at the bottom edge.

`Aurila.Components.Modals.AuBottomSheet`

```razor
<AuButton Clicked="@(() => _open = true)">Options</AuButton>
<AuBottomSheet @bind-Open="_open" HtmlTitleAttr="Options">
    <AuButton Clicked="@(() => _open = false)">Done</AuButton>
</AuBottomSheet>

@code { private bool _open; }
```

## Rendering and behavior

Adds `au-bottom-sheet`. JavaScript tracks dragging, snapping and resizing. A drag dismissal calls `RequestClose()`, which delegates to `HideAsync()`. Handle the same bound close request for the scrim and platform Back. Include a visible close action.

`dialog.au-modal` carries `aria-modal="true"` with `au-modal__scrim` and `au-modal__content-area`. `au-modal--opening` and `au-modal--closing` mark transitions. The `open` attribute stays during closing. `ShowAsync()` and `HideAsync()` request updates through `OpenChanged`. Bind `Open` to accept them. See [modal lifecycle](../feedback.md).

## Parameters

### From [AuModalBase](bases.md#aumodalbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `Open` | `bool` | `false` | Parent-owned visibility. |
| `OpenChanged` | `EventCallback<bool>` | — | Request to change visibility. Feed it back via binding. |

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
| `Appearance` | `IAppearance<AuBottomSheet>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
