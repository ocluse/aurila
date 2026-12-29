[Reference](README.md) / Navigation · [Source](../../Aurila/Components/Navigation/AuNavHost.cs)

# AuNavHost

Render the current browser entry and provide an `INavigator` to descendants.

`Aurila.Components.Navigation.AuNavHost`

```razor
<AurilaApp>
    <AuNavHost StartPage="@typeof(CatalogPage)" MaxRetainedPages="2" TransitionDuration="0">
        <LayoutTemplate>
            <AuText>@context.CurrentRoute</AuText>
            @context.Content
        </LayoutTemplate>
    </AuNavHost>
</AurilaApp>
```

## Rendering and behavior

Uses `CatalogPage` and the [registered routes from the walkthrough](../navigation.md). The pages container is `div.nav-host`. Although the host inherits styling parameters, it renders a fixed class and skips `GetAppliedAttributes()`. Put wrapper styles in `LayoutTemplate`. It receives content, navigator, route and page type. Each entry has an `au-page` wrapper. See [lifetime and transition CSS](../navigation-state.md) and [guards](../navigation-guards.md).

## Parameters

The inherited styling API below is visible to Razor but unused by this renderer.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `StartPage` | `Type?` | — | **Editor required.** Page type used at an unmapped root. |
| `LayoutTemplate` | `RenderFragment<NavHostLayoutContext>?` | — | Shared shell. Render `context.Content` once. |
| `MaxRetainedPages` | `int` | `4` | Budget for retained pages, including a retained current page. A negative value disables the limit. |
| `TransitionDuration` | `int` | `300` | Time in milliseconds allowed for page transitions. |

### From [AuControlBase](bases.md#aucontrolbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Class` | `string?` | — | Inherited but ignored on the fixed host wrapper. |
| `ClassBuilder` | `Action<ClassBuilder>?` | — | Inherited but ignored on the fixed host wrapper. |
| `Style` | `string?` | — | Inherited but ignored on the fixed host wrapper. |
| `StyleBuilder` | `Action<StyleBuilder>?` | — | Inherited but ignored on the fixed host wrapper. |
| `AdditionalAttributes` | `IReadOnlyDictionary<string, object>?` | — | Inherited but ignored on the fixed host wrapper. |
| `HtmlTitleAttr` | `string?` | — | Inherited but ignored on the fixed host wrapper. |
| `HtmlIdAttr` | `string?` | — | Inherited but ignored on the fixed host wrapper. |
| `Appearance` | `IAppearance<AuNavHost>?` | — | Inherited but ignored on the fixed host wrapper. |
| `Modifier` | `ModifiersBuilder?` | — | Inherited but ignored on the fixed host wrapper. |
