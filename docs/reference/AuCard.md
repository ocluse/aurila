[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuCard.cs)

# AuCard

Group a header, body and footer, optionally as one action.

`Aurila.Components.Layout.AuCard`

```razor
<AuCard>
    <HeaderContent>Monthly plan</HeaderContent>
    <ChildContent>Cancel any time</ChildContent>
    <FooterContent><AuButton>Choose</AuButton></FooterContent>
</AuCard>
```

## Rendering and behavior

`au-card` contains optional `au-card__header`, `au-card__content` and optional `au-card__footer`. Use one destination on the whole card or leave the card passive and place actions in the slots. Avoid nested interactive elements.

A passive `div` becomes `au-interactive-container` when clickable. Resolved enabled links use `a`. Other interactive containers get `role="button"` or `role="link"` and `tabindex="0"`. Disabled ones get `aria-disabled="true"` and `tabindex="-1"`. JavaScript handles Enter and button Space.

`To` or `Clicked` activates a container. Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `HeaderContent` | `RenderFragment?` | — | Optional content before the body. |
| `HeaderClass` | `string?` | — | Extra header wrapper classes. |
| `FooterContent` | `RenderFragment?` | — | Optional content after the body. |
| `FooterClass` | `string?` | — | Extra footer wrapper classes. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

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
| `Appearance` | `IAppearance<AuCard>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
