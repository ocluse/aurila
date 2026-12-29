[Reference](README.md) / Navigation · [Source](../../Aurila/Components/Navigation/AuAdaptiveNavigation.cs)

# AuAdaptiveNavigation

Group route-aware destinations and choose a common matching policy.

`Aurila.Components.Navigation.AuAdaptiveNavigation`

```razor
<AuAdaptiveNavigation DefaultMatchMode="ActiveMatch.Exact">
    <AuAdaptiveNavigationItem To="@(NavTarget.ToUrl("/"))">Home</AuAdaptiveNavigationItem>
</AuAdaptiveNavigation>
```

## Rendering and behavior

`nav.au-adaptive-navigation` cascades itself to items and listens for navigation changes. Use [AuAdaptiveNavigationLayout](AuAdaptiveNavigationLayout.md) for placement. Provide an accessible name when there are several navigation regions.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `DefaultMatchMode` | `ActiveMatch` | `ActiveMatch.Prefix` | Fallback active-route comparison for descendants. |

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
| `Appearance` | `IAppearance<AuAdaptiveNavigation>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
