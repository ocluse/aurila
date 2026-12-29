[Reference](README.md) / Navigation · [Source](../../Aurila/Components/Navigation/AuBottomNavigation.cs)

# AuBottomNavigation

Group destinations in a bottom bar, with local or URL-driven selection.

`Aurila.Components.Navigation.AuBottomNavigation`

```razor
<AuBottomNavigation>
    <AuBottomNavigationItem Selected="@(!_saved)" Clicked="@(() => _saved = false)">All</AuBottomNavigationItem>
    <AuBottomNavigationItem Selected="_saved" Clicked="@(() => _saved = true)">Saved</AuBottomNavigationItem>
</AuBottomNavigation>
<AuText>@(_saved ? "Saved items" : "All items")</AuText>

@code { private bool _saved; }
```

## Rendering and behavior

`nav.au-bottom-navigation` contains its children directly. Put it in a scaffold's `BottomBar` and style it for the available space. Local selection in this example leaves the address and Back history unchanged.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |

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
| `Appearance` | `IAppearance<AuBottomNavigation>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
