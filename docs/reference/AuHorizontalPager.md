[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuHorizontalPager.cs)

# AuHorizontalPager

Swipe between a known number of indexed panels.

`Aurila.Components.Layout.AuHorizontalPager`

```razor
<AuHorizontalPager PageCount="3" @bind-CurrentPage="_page" PageSpacing="12">
    <PageContent>Step @(context + 1)</PageContent>
</AuHorizontalPager>

@code { private int _page; }
```

## Rendering and behavior

Each `PageContent` receives an integer starting at zero. When decreasing the count, also bring `CurrentPage` into range. For a collection of models use [AuHorizontalListPager](AuHorizontalListPager.md).

`div.au-horizontal-pager` uses horizontal scroll snap. Every `div.au-pager__page` receives `data-page-index`. If the parent declines an index change, the pager scrolls back. With `UserScrollEnabled="false"` drive the index programmatically. Implement page count and page content in a derived pager.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `PageCount` | `int` | `0` | **Editor required.** Number of pages to render. |
| `PageContent` | `RenderFragment<int>` | — | **Editor required.** Template receiving a zero-based index. |

### From [AuHorizontalPagerBase](bases.md#auhorizontalpagerbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `CurrentPage` | `int` | `0` | Zero-based controlled index. |
| `CurrentPageChanged` | `EventCallback<int>` | — | Proposed page after a scroll. |
| `UserScrollEnabled` | `bool` | `true` | Allow scrolling by the user. |
| `PageSpacing` | `CssLength?` | — | Gap between adjacent pages. |
| `ContentPadding` | `PaddingValues?` | — | Insets around pager content. |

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
| `Appearance` | `IAppearance<AuHorizontalPager>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
