[Documentation](README.md) / [Navigation](navigation.md) / State and layouts

# Restore the right state when a user returns

Imagine opening a book from a filtered catalog and pressing Back. The URL can reconstruct the filter. A history entry can remember a local option. Keeping the catalog mounted can also preserve its scroll element and loaded rows. Choose the smallest mechanism that covers each need.

| Data | API | Lifetime |
| --- | --- | --- |
| Book identity, search or tab | `[RouteParameter]`, `[QueryParameter]` | Part of a copied URL |
| Object derived from those values | `[RouteArgument]` | Recreated by a matching route's factory |
| Small serializable view state | `[NavigationState]` | Stored on this browser history entry, recoverable on same-entry reload where available |
| Optional runtime object | `[NavigationState(StateScope.Memory)]` | Held by the running host for the entry, lost on reload or removal |
| Rendered controls, DOM and component fields | `ISingletonPage` | While retained within the host budget |

## Send and persist state

In the [catalog example](navigation.md), add `ReadingPosition.cs`.

```csharp
namespace AurilaDemo;
public sealed record ReadingPosition(int Chapter);
```

On `CatalogPage`, include a link with a typed payload.

```razor
<AuButton To="@(NavTarget.To<BookPage>(new { id = 1 }))"
          State="@(new ReadingPosition(4))">Resume chapter 4</AuButton>
```

Add this block to `BookPage.razor` alongside the existing code. Go to chapter 5, then reload the same entry and compare that with pasting its URL into a fresh tab.

```razor
<AuText>Chapter @(Position?.Chapter ?? 1)</AuText>
<AuButton Clicked="NextChapter">Next chapter</AuButton>

@code {
    [Parameter, NavigationState(Name = "reading")]
    public ReadingPosition? Position { get; set; }

    [Parameter, NavigationState(StateScope.Memory)]
    public List<string>? Highlights { get; set; }

    private async Task NextChapter()
    {
        Position = new ReadingPosition((Position?.Chapter ?? 1) + 1);
        await PersistStateAsync();
    }
}
```

A non-null payload must be assignable to **exactly one** state property on the destination. The host matches by type. `Name` controls the storage key. Two compatible properties, including a broad `object` property, can make a payload ambiguous. Wrap related fields in a record. No matching property also fails navigation. Check the logs for faults in asynchronous navigation requests.

You can equivalently call `Nav.Navigate<BookPage>(state: new ReadingPosition(4), routeValues: new { id = 1 })`. For fresh data at click time use `GetState`. The host captures all declared state when persisting, separating entry and memory values. Entry values use JSON. Missing or unreadable state falls back to the property's type default. Keep payloads small and keep secrets out of browser history.

**Persist while current.** The host attempts capture before its own navigation operations. `PersistStateAsync()` checks that the current instance and ledger entry still correspond. After a browser traversal that can be too late. Persist meaningful edits early. A fresh link must still work without any payload.

## Entry reuse and eviction

A normal page is rebuilt when you leave and later revisit its entry. A page with `@implements ISingletonPage` can stay mounted. When navigating to a singleton destination the host looks for an app entry matching the generated path, including query, case-insensitively. It can traverse to an existing entry instead of appending or replacing. An already current match is a no-op. Avoid relying on another navigation to the same URL to deliver fresh state.

- `/?format=Audio` and `/?format=Print` may have separate instances of the same page type.
- `MaxRetainedPages` defaults to 4 and counts a retained current page. The least recently shown inactive instances are evicted first. Zero leaves no inactive retention budget. A negative value disables the overflow limit.
- Evicting an instance and deleting its history entry are separate operations. Rebuild from route and declared state even for retained pages.
- A replacement with the same entry key and page type rebinds the existing page without a transition. A push can create another entry. Data keyed by route values belongs in parameter handling, not solely in initialization.

## Page lifecycle

Derive routed components from [AuPage](reference/bases.md#aupage). The renderer supplies `PageBindingContext`. Ordinary route, query, argument and state properties require public setters and `[Parameter]`. An initialized `QueryParam<T>` holder is the exception.

| Hook | Appropriate work |
| --- | --- |
| `OnInitializedInternal()` | Read initial query holders, [register a guard](navigation-guards.md) or subscribe to events once. |
| `OnParametersSetInternal()` | Compare route values to the last applied values and refresh changed data. Both synchronous Blazor hooks are sealed by `AuPage`. |
| `OnParametersSetAsync()` | Await route-dependent loading. Cancel superseded requests so a stale result cannot overwrite a newer filter. |
| `OnSuspended()` | Pause work after a retained page leaves. `PageHidden` has been canceled. |
| `OnResumed()` | Restart visible work on a retained instance using the renewed `PageHidden` token. |
| `Dispose(bool disposing)` | Unsubscribe and call the base implementation. `PageDisposed` is canceled on teardown, which also cancels linked visibility work. |

Capture the current token for each operation. A request that should survive temporary hiding can use `PageDisposed`. A poll that should stop when hidden can use `PageHidden`. Neither replaces cancellation when the user changes filters while staying on the same page. For changes from callbacks outside Blazor events, `NotifyStateChanged()` schedules a render.

## Shared application shell

Replace the catalog's `App.razor` with the following. The layout persists around the host content, including the retained entries. Render `context.Content` exactly once. `NavHostLayoutContext` also exposes `Nav`, `CurrentRoute` and `CurrentPageType`.

```razor
<AurilaApp>
    <AuNavHost StartPage="@typeof(CatalogPage)" MaxRetainedPages="3" TransitionDuration="200">
        <LayoutTemplate>
            <AuAdaptiveNavigationLayout>
                <Navigation>
                    <AuAdaptiveNavigation DefaultMatchMode="ActiveMatch.Prefix">
                        <AuAdaptiveNavigationItem To="@(NavTarget.To<CatalogPage>())"
                                                  MatchMode="ActiveMatch.Exact">
                            Catalog
                        </AuAdaptiveNavigationItem>
                        <AuAdaptiveNavigationItem To="@(NavTarget.To<BookPage>(new { id = 1 }))">
                            First book
                        </AuAdaptiveNavigationItem>
                    </AuAdaptiveNavigation>
                </Navigation>
                <ChildContent>@context.Content</ChildContent>
            </AuAdaptiveNavigationLayout>
        </LayoutTemplate>
    </AuNavHost>
</AurilaApp>
```

[Adaptive layout](reference/AuAdaptiveNavigationLayout.md) switches between a bottom bar and compact or expanded rail. [Bottom navigation](reference/AuBottomNavigation.md) is useful when placement is fixed. Both item types let `Selected` explicitly override automatic selection.

`RouteMatching.IsActive` ignores query, fragment and trailing slash and compares paths case-insensitively. Exact requires the same path. Prefix matches whole segments, so `/books` includes `/books/12` but excludes `/bookshelf`. A root prefix matches every rooted path. Use exact for Home. Use explicit selection for query-only tabs.

## Page classes and transitions

Core wraps each page in `div.au-page`. One state class is present at a time. During the delay, incoming and outgoing pages can coexist. Apply styles globally because the wrappers are created by the host.

| Phase | Class |
| --- | --- |
| Arriving | `au-page--entering` |
| Leaving | `au-page--exiting` |
| Current after transition | `au-page--active` |
| Retained off screen | `au-page--inactive` |

Push and forward add `au-page--navigation-push` during transition. Back and multi-entry jumps add `au-page--navigation-pop`. Replace has no direction class. The host waits `TransitionDuration` milliseconds (default 300). Match the CSS timing or set the delay to zero without animation.

```css
.nav-host { display: grid; grid-template-columns: minmax(0, 1fr); }
.nav-host > .au-page { grid-area: 1 / 1; min-width: 0; }
.nav-host > .au-page--inactive { display: none; }
.au-page--exiting { visibility: hidden; }
@media (prefers-reduced-motion: no-preference) {
    .au-page--entering.au-page--navigation-push { animation: arrive 200ms ease-out; }
    .au-page--entering.au-page--navigation-pop { animation: arrive 200ms ease-out; --from: -1rem; }
}
@keyframes arrive {
    from { opacity: 0; transform: translateX(var(--from, 1rem)); }
    to { opacity: 1; transform: translateX(0); }
}
```

See [page storage](../Aurila/Services/Navigation/PageStore.cs), [parameter binding](../Aurila/Services/Navigation/PageParametersCache.cs), [page lifecycle](../Aurila/Components/Navigation/AuPage.cs) and [rendering](../Aurila/Components/Navigation/Internal/PageRenderer.cs).
