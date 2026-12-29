[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuLazyList.cs)

# AuLazyList

Render all loaded items and ask a pager for more at scroll boundaries.

`Aurila.Components.Layout.AuLazyList<TCursor, TItem>`

```razor
@using Ocluse.LiquidSnow.Data

<AuScrollBox Style="height: 320px">
    <AuLazyList @key="Results" Pager="Results" ItemKey="@(row => row.Id)">
        <ItemTemplate>@context.Title</ItemTemplate>
        <PlaceholderTemplate>Loading row @(context + 1)…</PlaceholderTemplate>
        <EmptyTemplate>No matches</EmptyTemplate>
        <ErrorTemplate>Try the search again.</ErrorTemplate>
    </AuLazyList>
</AuScrollBox>

@code {
    public record Row(int Id, string Title);
    [Parameter, EditorRequired] public IPager<int, Row> Results { get; set; } = default!;
}
```

## Rendering and behavior

Provide the pager as a parent parameter. This component emits fragments directly without a list wrapper. A stable `ItemKey` takes precedence over a pager's `IItemKeyProvider<TItem>`. Without either the template is unkeyed. Use `@key` on the whole list when changing pager instances to renew subscriptions. See [loading and paging](../collections.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Pager` | `IPager<TCursor, TItem>` | — | **Editor required.** LiquidSnow pager. |
| `ItemTemplate` | `RenderFragment<TItem>` | — | **Editor required.** Content for each item. |
| `ItemKey` | `Func<TItem, object>?` | — | Stable, unique identity for each item subtree. |
| `EmptyTemplate` | `RenderFragment?` | — | Shown for an empty collection. |
| `ErrorTemplate` | `RenderFragment?` | — | Content for a failed refresh. |
| `PlaceholderTemplate` | `RenderFragment<int>?` | — | Loading item template receiving a placeholder index. |
| `InvertedScroll` | `bool` | `false` | Swap start/end paging signals. |
