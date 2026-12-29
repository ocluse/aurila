[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuScaffold.cs)

# AuScaffold

Keep persistent bars and overlays separate from the page body.

`Aurila.Components.Layout.AuScaffold`

```razor
<AuScaffold>
    <TopBar><AuTopAppBar><Title>Orders</Title></AuTopAppBar></TopBar>
    <ChildContent><AuScrollBox>Order history</AuScrollBox></ChildContent>
    <BottomBar>3 orders</BottomBar>
    <FloatingActionButton><AuFloatingActionButton>New</AuFloatingActionButton></FloatingActionButton>
    <SnackbarHost><AuSnackbarHost /></SnackbarHost>
</AuScaffold>
```

## Rendering and behavior

`div.au-scaffold` provides `header.au-scaffold__topbar`, `main.au-scaffold__content`, `footer.au-scaffold__bottombar`, `div.au-scaffold__fab` (with `au-scaffold__fab__content`) and `div.au-scaffold__snackbarhost`. Set the slot's class or builder to target its wrapper. [Supply layout CSS](../layout-and-buttons.md) to position these regions in a core-only app. Each wrapper starts with its built-in class, invokes the matching builder and then appends the supplied class string.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `TopBar` | `RenderFragment?` | — | Content in the top bar region. |
| `TopBarClass` | `string?` | — | Extra classes on the slot wrapper. |
| `BuildTopBarClass` | `Action<ClassBuilder>?` | — | Callback for the slot wrapper classes. |
| `ChildContent` | `RenderFragment?` | — | Content in the child content region. |
| `ChildContentClass` | `string?` | — | Extra classes on the slot wrapper. |
| `BuildChildContentClass` | `Action<ClassBuilder>?` | — | Callback for the slot wrapper classes. |
| `BottomBar` | `RenderFragment?` | — | Content in the bottom bar region. |
| `BottomBarClass` | `string?` | — | Extra classes on the slot wrapper. |
| `BuildBottomBarClass` | `Action<ClassBuilder>?` | — | Callback for the slot wrapper classes. |
| `FloatingActionButton` | `RenderFragment?` | — | Content in the floating action button region. |
| `FloatingActionButtonClass` | `string?` | — | Extra classes on the slot wrapper. |
| `BuildFloatingActionButtonClass` | `Action<ClassBuilder>?` | — | Callback for the slot wrapper classes. |
| `SnackbarHost` | `RenderFragment?` | — | Content in the snackbar host region. |
| `SnackbarHostClass` | `string?` | — | Extra classes on the slot wrapper. |
| `BuildSnackbarHostClass` | `Action<ClassBuilder>?` | — | Callback for the slot wrapper classes. |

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
| `Appearance` | `IAppearance<AuScaffold>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
