[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuTopAppBar.cs)

# AuTopAppBar

Compose the leading action, title and trailing actions in a header.

`Aurila.Components.Layout.AuTopAppBar`

```razor
<AuTopAppBar>
    <NavigationIcon><AuButton>Back</AuButton></NavigationIcon>
    <Title>Reading list</Title>
    <Actions><AuButton>Sort</AuButton></Actions>
</AuTopAppBar>
```

## Rendering and behavior

`div.au-top-app-bar` exposes `au-top-app-bar__navigation-icon`, `au-top-app-bar__title` and `au-top-app-bar__actions`. These are content slots. Wire back handling yourself, accounting for deep links as in [navigation](../navigation.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `NavigationIcon` | `RenderFragment?` | — | Leading navigation action. |
| `Title` | `RenderFragment?` | — | Title fragment. |
| `Actions` | `RenderFragment?` | — | Trailing actions. |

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
| `Appearance` | `IAppearance<AuTopAppBar>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
