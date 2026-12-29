[Documentation](README.md) / Collections

# Scroll, refresh and page through data

Use [AuScrollBox](reference/AuScrollBox.md) when you already have the content. Add [AuLazyList](reference/AuLazyList.md) to load additional rows near an edge. [AuPullToRefreshBox](reference/AuPullToRefreshBox.md) includes a scroll box of its own. Horizontal pagers show one full panel at a time.

## Control a viewport

```razor
<AuRow Gap="8">
    <AuButton Clicked="@(() => _viewport!.ScrollToPositionAsync(120))">120 pixels</AuButton>
    <AuButton Clicked="@(() => _viewport!.ScrollToPositionAsync(.5))">Halfway</AuButton>
    <AuButton Clicked="@(() => _viewport!.ScrollToStartAsync())">Start</AuButton>
</AuRow>
<AuScrollBox @ref="_viewport" Style="height: 16rem">
    @for (int i = 0; i < 100; i++)
    {
        <AuText Padding="6">Row @(i + 1)</AuText>
    }
</AuScrollBox>

@code { private AuScrollBox? _viewport; }
```

**Overload selection matters.** `1` moves to pixel 1. `1.0` moves to the end. The fractional overload clamps to 0–1, measures the scrollable range and converts to pixels. `ScrollToStartAsync` and `ScrollToEndAsync` are convenient for vertical content. For horizontal scrolling use `Orientation="ScrollOrientation.Horizontal"` and the axis-aware position overloads.

The viewport must have a finite extent. A 100% height needs a parent with a definite height. In a flex or grid layout try `min-height: 0` on the shrinking parent. Child components can receive `[CascadingParameter] public IScrollController? Scroll { get; set; }` from `Aurila.Contracts.Layout`. Its `ScrollChanged` is a .NET event. Subscribe to the controller and unsubscribe on disposal. The JS bridge throttles notifications (300ms).

| `ScrollChangedEventArgs` property | Meaning on the active axis |
| --- | --- |
| `ScrollPosition` | Scroll top or left in pixels |
| `ScrollSize` | Total content extent |
| `ClientSize` | Visible extent |
| `Progress` | Absolute position divided by scrollable distance, or 0 when there is no overflow |

## Build a working paged grid

Save this as `Shelf.razor` and put `<Shelf />` inside the [starter root](getting-started.md). The example uses LiquidSnow's data contracts, which Aurila uses for paging. The nested source simulates 200 records locally. Replace that source with your own asynchronous loader for a server-backed collection.

```razor
@using Ocluse.LiquidSnow.Data

<AuButton Clicked="Refresh" Disabled="_busy">Refresh</AuButton>
<AuPullToRefreshBox Style="height: 18rem" IsRefreshing="_busy" RefreshRequested="Refresh">
    <PeekContent>Pull to update</PeekContent>
    <RefreshIndicatorContent>Refreshing…</RefreshIndicatorContent>
    <ChildContent>
        <AuGrid ColumnDefinitions="4rem minmax(0, 1fr)" Gap="8">
            <AuText>Number</AuText>
            <AuText>Title</AuText>
            <AuLazyList @key="_pager" Pager="_pager" ItemKey="@(item => item.Id)">
                <ItemTemplate>
                    <AuGrid Subgrid="true" PaddingVertical="6">
                        <AuText>@context.Id</AuText>
                        <AuText>@context.Title</AuText>
                    </AuGrid>
                </ItemTemplate>
                <PlaceholderTemplate>
                    <AuGridItem FullWidth="true">Loading row @(context + 1)…</AuGridItem>
                </PlaceholderTemplate>
                <EmptyTemplate><AuGridItem FullWidth="true">No books</AuGridItem></EmptyTemplate>
                <ErrorTemplate><AuGridItem FullWidth="true">Refresh to retry</AuGridItem></ErrorTemplate>
            </AuLazyList>
        </AuGrid>
    </ChildContent>
</AuPullToRefreshBox>

@code {
    private record Book(int Id, string Title);

    private sealed class ShelfSource : IDataSource<int?, Book>
    {
        public Task<int?> GetRefreshCursorAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<int?>(0);

        public Task<LoadResult<int?, Book>> LoadAsync(
            LoadRequest<int?> request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int start = request.Cursor ?? 0;
            int count = Math.Min(request.PageSize, 200 - start);
            var rows = Enumerable.Range(start + 1, count)
                .Select(i => new Book(i, $"Book {i}")).ToArray();
            return Task.FromResult(new LoadResult<int?, Book>
            {
                Items = rows,
                NextCursor = start + count < 200 ? start + count : null,
                PreviousCursor = start > 0 ? Math.Max(0, start - request.PageSize) : null
            });
        }
    }

    private readonly MutableKeyedPager<int?, Book, int> _pager =
        new(new ShelfSource(), book => book.Id);
    private bool _busy;

    protected override Task OnInitializedAsync() => Refresh();

    private async Task Refresh()
    {
        if (_busy) return;
        _busy = true;
        try { await _pager.RefreshAsync(); }
        finally { _busy = false; }
    }
}
```

### Who owns what

- The **source** defines cursor meaning and when each direction ends. Here the cursor is a zero-based offset. The pager owns requests, load states and loaded items. Start the first refresh yourself.
- The **scroll box** publishes boundary signals. At position zero the list calls `ReachedStart()`. Otherwise progress above 0.99 triggers `ReachedEnd()`. `InvertedScroll` swaps those calls without reversing markup. If the first batch fits entirely, there may be no scroll gesture to request another one.
- The **list** listens to pager collection and state changes and renders all loaded items. This is incremental loading without DOM virtualization. A rendered fragment introduces no layout wrapper, so a subgrid row can share the outer columns.
- **Identity** works at two levels. `ItemKey` keeps a row subtree associated with its model after insertion or sorting. Here the keyed pager also supplies identity, so the explicit `ItemKey` can be omitted. `@key="_pager"` recreates the list and its subscriptions when you replace the entire pager after a filter change.
- **Refresh** is controlled by the parent. Pull and button share one method, including duplicate-request protection. The `finally` block clears the indicator after failure, too. Pass cancellation through real loaders and cancel obsolete requests when switching filters.

### Loading states

`PlaceholderTemplate` runs once per page-size slot with a zero-based index. Prepend and append loading place placeholders before or after content. Refresh loading shows placeholders in the main region. A settled empty collection uses `EmptyTemplate` and a failed refresh uses `ErrorTemplate`. Defaults are “Loading...”, “No items found.” and “An error occurred.” The refresh error template is not a general handler for every incremental load failure.

## Swipe between panels

Use [AuHorizontalPager](reference/AuHorizontalPager.md) for a count and an index, or [AuHorizontalListPager](reference/AuHorizontalListPager.md) for an item template. Both render every panel and use CSS scroll snap.

```razor
<AuHorizontalListPager Items="_pages" @bind-CurrentPage="_page" PageSpacing="8">
    <ItemTemplate><AuSurface Padding="24">@context</AuSurface></ItemTemplate>
</AuHorizontalListPager>
<AuRow Gap="12">
    <AuButton Disabled="@(_page == 0)" Clicked="@(() => _page--)">Previous</AuButton>
    <AuText>@(_page + 1) / @_pages.Length</AuText>
    <AuButton Disabled="@(_page >= _pages.Length - 1)" Clicked="@(() => _page++)">Next</AuButton>
</AuRow>

@code {
    private readonly string[] _pages = ["Overview", "Contents", "Reviews"];
    private int _page;
}
```

The component proposes a zero-based `CurrentPageChanged` when the visible panel changes. If the parent leaves `CurrentPage` unchanged, the pager scrolls back. To restrict movement to your buttons, set `UserScrollEnabled="false"`.

See [scroll controller](../Aurila/Contracts/Layout/IScrollController.cs), [lazy list](../Aurila/Components/Layout/AuLazyList.cs) and [pager base](../Aurila/Components/Layout/AuHorizontalPagerBase.cs).
