[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuPullToRefreshBox.cs)

# AuPullToRefreshBox

Request a refresh from a pull gesture above scrollable content.

`Aurila.Components.Layout.AuPullToRefreshBox`

```razor
<AuPullToRefreshBox IsRefreshing="_busy" RefreshRequested="Refresh">
    <PeekContent>Pull to refresh</PeekContent>
    <RefreshIndicatorContent>Updating…</RefreshIndicatorContent>
    <ChildContent>Last updated @_updated</ChildContent>
</AuPullToRefreshBox>

@code {
    private bool _busy;
    private DateTime _updated = DateTime.Now;
    private async Task Refresh()
    {
        if (_busy) return;
        _busy = true;
        try { await Task.Delay(500); _updated = DateTime.Now; }
        finally { _busy = false; }
    }
}
```

## Rendering and behavior

`div.au-pull-to-refresh-box` owns an [AuScrollBox](AuScrollBox.md) with `au-pull-to-refresh-box__content` and a `au-pull-to-refresh-box__peek-content` region. While `IsRefreshing`, the `au-pull-to-refresh-box__content__refresh-indicator` wrapper displays the refresh fragment. Replace the delay with data loading. Offer a button for users without pull gestures.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `IsRefreshing` | `bool` | `false` | Parent-owned refresh state. |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `RefreshIndicatorContent` | `RenderFragment?` | — | Custom refresh indicator. |
| `PeekContent` | `RenderFragment?` | — | Content behind the pull surface. |
| `RefreshRequested` | `EventCallback` | — | Gesture callback. Update `IsRefreshing` while loading. |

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
| `Appearance` | `IAppearance<AuPullToRefreshBox>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
