[Reference](README.md) / Navigation · [Source](../../Aurila/Components/Navigation/AuAdaptiveNavigationLayout.cs)

# AuAdaptiveNavigationLayout

Place persistent navigation beside or below the current page.

`Aurila.Components.Navigation.AuAdaptiveNavigationLayout`

```razor
<AuAdaptiveNavigationLayout>
    <Navigation><AuAdaptiveNavigation>Library</AuAdaptiveNavigation></Navigation>
    <ChildContent>Page content</ChildContent>
</AuAdaptiveNavigationLayout>
```

## Rendering and behavior

`div.au-adaptive-navigation-layout` wraps `aside.au-adaptive-navigation-layout__navigation` and `main.au-adaptive-navigation-layout__content`. It adds a generated instance class and a presentation suffix, `--bottom-bar` (0–899px), `--compact-rail` (900–1199px), or `--expanded-rail` (1200px and up). Defaults start expanded until measured. Use `AdaptiveNavBreakpoint(minWidth, maxWidth, presentation)` for custom ranges. Media rules use viewport width while the class follows measured element width. See [application shells](../navigation-state.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Navigation` | `RenderFragment?` | — | Navigation region in the layout. |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `Breakpoints` | `IReadOnlyList<AdaptiveNavBreakpoint>?` | — | Responsive overrides. Use non-overlapping ranges. |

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
| `Appearance` | `IAppearance<AuAdaptiveNavigationLayout>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
