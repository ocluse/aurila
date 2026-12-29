[Reference](README.md) / Modals · [Source](../../Aurila/Components/Modals/AuDialog.cs)

# AuDialog

Ask for confirmation with parent-controlled visibility.

`Aurila.Components.Modals.AuDialog`

```razor
<AuButton Clicked="@(() => _open = true)">Review</AuButton>
<AuDialog @bind-Open="_open" HtmlTitleAttr="Review changes">
    <AuText>Ready to save?</AuText>
    <AuButton Clicked="@(() => _open = false)">Cancel</AuButton>
</AuDialog>
@code { private bool _open; }
```

## Rendering and behavior

Adds `au-dialog`. Keep the component mounted through closing so that its animation can finish. A confirm button should commit the draft before closing. See [dialog results and focus](../feedback.md).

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
| `Appearance` | `IAppearance<AuDialog>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
