[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuSurface.cs)

# AuSurface

Apply a background, border, shape and spacing to one region.

`Aurila.Components.Layout.AuSurface`

```razor
<AuSurface Background="#eef5ff" Color="#15365d" Shape="@(Shape.Rounded(12))"
           Border="1px solid #9ab" Padding="16">
    Delivery in 3–5 days
</AuSurface>
```

## Rendering and behavior

`au-surface` receives CSS from the shared style pipeline. Supply a border style (for example `solid`) as well as thickness. Shapes include `None`, `Pill`, `Circle`, `Rounded` and `Cut`. Use equal dimensions for a circle.

A passive `div` becomes `au-interactive-container` when clickable. Resolved enabled links use `a`. Other interactive containers get `role="button"` or `role="link"` and `tabindex="0"`. Disabled ones get `aria-disabled="true"` and `tabindex="-1"`. JavaScript handles Enter and button Space.

`To` or `Clicked` activates a container. Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `Background` | `string?` | — | CSS background shorthand. |
| `Color` | `string?` | — | Foreground CSS color. |
| `Border` | `string?` | — | CSS border shorthand, including line style. |
| `Shape` | `IShape?` | — | Corner or clipping treatment. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |
| `BorderColor` | `string?` | — | Override the border color. |
| `BorderWidth` | `CssLength?` | — | Override the border thickness. |
| `Padding`, `PaddingHorizontal`, `PaddingVertical`, `PaddingTop`, `PaddingBottom`, `PaddingRight`, `PaddingLeft` | `CssLength?` | — | Inside spacing. A side overrides its axis, which overrides the all-sides value. |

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
| `Appearance` | `IAppearance<AuSurface>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
