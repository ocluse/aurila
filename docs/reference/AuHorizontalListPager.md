[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuHorizontalListPager.cs)

# AuHorizontalListPager

Swipe between items in an ordered collection.

`Aurila.Components.Layout.AuHorizontalListPager<TItem>`

```razor
<AuHorizontalListPager Items="_cities" @bind-CurrentPage="_index"
                       ContentPadding="@(PaddingValues.Symmetric(4, 12))">
    <ItemTemplate><AuText>@context</AuText></ItemTemplate>
</AuHorizontalListPager>

@code {
    private readonly string[] _cities = ["Nairobi", "Accra", "Dakar"];
    private int _index;
}
```

## Rendering and behavior

`ItemTemplate` receives the item itself. The current page tracks an index, so after sorting or removing items, choose the desired index again. All templates are mounted. For incremental fetching see [AuLazyList](AuLazyList.md).

`div.au-horizontal-pager` uses horizontal scroll snap. Every `div.au-pager__page` receives `data-page-index`. If the parent declines an index change, the pager scrolls back. With `UserScrollEnabled="false"` drive the index programmatically. Implement page count and page content in a derived pager.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<TItem>` | `Array.Empty<TItem>()` | **Editor required.** Options or pages in display order. |
| `ItemTemplate` | `RenderFragment<TItem>` | — | **Editor required.** Content for each item. |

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
| `Appearance` | `IAppearance<AuHorizontalListPager<TItem>>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
