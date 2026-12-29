[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuIconButton.cs)

# AuIconButton

Give a compact, icon-only action an accessible name.

`Aurila.Components.Controls.AuIconButton`

```razor
<AuIconButton Width="40" Height="40" Clicked="@(() => _count++)"
              AdditionalAttributes="_attributes">
    <AuIcon Content="@Plus" />
</AuIconButton>

@code {
    private int _count;
    private const string Plus = "<path d='M12 4v16M4 12h16'/>";
    private readonly Dictionary<string, object> _attributes = new() { ["aria-label"] = "Add item" };
}
```

## Rendering and behavior

Adds `au-button-base au-icon-button`. The child supplies the graphic. Size the hit area on the button and the graphic on [AuIcon](AuIcon.md).

Renders `button type="button" role="button"` by default or an anchor when enabled with a resolved URL. Disabled uses a native disabled button even with a destination. Registers with `AuForm`.

Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

## Parameters

### From [AuButtonBase](bases.md#aubuttonbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | **Editor required.** Content rendered inside the component. |
| `Padding`, `PaddingHorizontal`, `PaddingVertical`, `PaddingTop`, `PaddingBottom`, `PaddingRight`, `PaddingLeft` | `CssLength?` | — | Inside spacing. A side overrides its axis, which overrides the all-sides value. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |
| `Width` | `CssLength?` | — | Requested width. |
| `Height` | `CssLength?` | — | Requested height. |
| `MinWidth` | `CssLength?` | — | Lower bound on width. |
| `MaxWidth` | `CssLength?` | — | Upper bound on width. |
| `MinHeight` | `CssLength?` | — | Lower bound on height. |
| `MaxHeight` | `CssLength?` | — | Upper bound on height. |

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
| `Appearance` | `IAppearance<AuIconButton>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
