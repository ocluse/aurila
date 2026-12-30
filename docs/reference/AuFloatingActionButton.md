[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuFloatingActionButton.cs)

# AuFloatingActionButton

Put a prominent action in a scaffold slot.

`Aurila.Components.Controls.AuFloatingActionButton`

```razor
<AuScaffold>
    <ChildContent>@(_adding ? "New draft" : "Notes")</ChildContent>
    <FloatingActionButton>
        <AuFloatingActionButton Clicked="@(() => _adding = true)">New note</AuFloatingActionButton>
    </FloatingActionButton>
</AuScaffold>

@code { private bool _adding; }
```

## Rendering and behavior

Adds `au-floating-action-button` directly to the clickable. The [scaffold](AuScaffold.md) supplies the placement wrapper. Set size and shape with CSS or an appearance. This control skips `AuButtonBase`.

Renders `button type="button" role="button"` by default or an anchor when enabled with a resolved URL. Disabled uses a native disabled button even with a destination. Registers with `AuForm`.

Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

### From [AuClickableBase](bases.md#auclickablebase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Submit` | `bool` | `false` | Set native button type to submit. Combining with a destination throws. |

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
| `Appearance` | `IAppearance<AuFloatingActionButton>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
