[Reference](README.md) / Navigation services

# Navigation API reference

For a runnable app, start with the [catalog walkthrough](../navigation.md). This page maps the public services involved in a navigation and shows how to test history without a browser.

| Where you are working | API | How to obtain it |
| --- | --- | --- |
| A page or clickable component | [INavigator](../../Aurila/Contracts/Navigation/INavigator.cs) | Inherited `Nav` on `AuPage` or a cascading parameter below `AuNavHost` |
| A layout | [NavHostLayoutContext](../../Aurila/Models/Navigation/NavHostLayoutContext.cs) | `LayoutTemplate` context or cascading parameter inside that template |
| A component or service building URLs | [IRouteGenerator](../../Aurila/Contracts/Navigation/IRouteGenerator.cs) | Inject from DI after `AddAurila` |
| A service interpreting app paths | [IRouteRegistry](../../Aurila/Contracts/Navigation/IRouteRegistry.cs) | Inject from DI after `AddAurila` |
| A history adapter or test | [INavigationLedger](../../Aurila/Contracts/Navigation/INavigationLedger.cs) | Scoped service or standalone `InMemoryNavigationLedger` |
| A browser-specific new-tab action | [ILinkOpener](../../Aurila/Contracts/ILinkOpener.cs) | Inject after [AddAurilaWeb](../web.md) |

Contracts live in `Aurila.Contracts.Navigation`, models in `Aurila.Models.Navigation` and enums in `Aurila.Enums.Navigation`. `ILinkOpener` is in `Aurila.Contracts`.

## Destinations and URL generation

`NavTarget` represents a destination before it is visited. The default struct is empty. `To<TPage>(routeValues, routeName)` and `To(pageType, routeValues, routeName)` populate `PageType`, `RouteValues` and `RouteName`. `ToUrl(url)` and the implicit string conversion populate `Url`. `ToString()` on a typed target yields the type name. Call `GetUrl` to obtain an address.

In the catalog app, add a component to generate a plain link and show what the receiver would get. This works outside a navigation host as long as services and routes are registered.

```razor
@inject IRouteGenerator Urls
@inject IRouteRegistry Routes

@if (_address is not null)
{
    <a href="@_address">Read @_key?.Slug</a>
}

@code {
    private string? _address;
    private BookKey? _key;

    protected override void OnInitialized()
    {
        var target = NavTarget.To<BookPage>(
            new { slug = "night-sky", view = "notes" }, routeName: "title");

        if (Urls.TryGetUrl(target, out var address))
        {
            _address = address;
            _key = Routes.Match(address)?.Argument as BookKey;
        }
    }
}
```

`IRouteGenerator` accepts `GetUrl(target)` and `GetUrl(pageType, routeValues, routeName)`. Its two nonthrowing forms are `TryGetUrl(target, out url)` and `TryGetUrl(pageType, routeValues, out url)`. Use a target to specify a route name with the try form. Generation checks that keys exist. To check syntactic route matching too, pass the generated app path to the registry and inspect the returned page type.

## Match and inspect a route

| Registry operation | Result |
| --- | --- |
| `Match(path)` | First matching `RouteMatch` or null. Matching invokes the registered argument factory. There is no automatic fallback at this layer. |
| `GetFallbackRoute(path)` | Configured fallback match with the supplied query and factory result, or null. The parameterless overload uses an empty path. |
| `GetRouteTemplate(pageType)` | First registered template for that page. A page can have several. |
| `ParseRouteParameters(path, template)` | Captured values for that template and the parsed query. A nonmatching template still leaves query values available. |

`RouteMatch.PageType` identifies the component, `Argument` is the factory result and `Parameters` holds the captures from the matched template. With several aliases use these captures instead of reparsing with the first registered template. Keep argument factories pure as lookup can run more than once.

`RouteParameters.Path` and `Query` are separate read-only maps. The default registry strips fragments, decodes escaped text and compares keys without case. A bare query key maps to an empty string. Later repeated query keys replace earlier values. Encode spaces as `%20` because a literal plus is preserved.

| Lookup | Behavior |
| --- | --- |
| `Exists(name)`, `Get(name)` | Check either map or read raw text. Path wins for duplicate names. |
| `Get<T>(name)` | Convert or return `default(T)`. A missing integer and an actual zero can look identical. |
| `GetRequired(name)`, `GetRequired<T>(name)` | Throw on absence or, for the typed form, failed conversion. |
| `TryGet<T>(name, out value)` | Check presence and conversion without conflating failure with zero. |
| `TryGetFromPath<T>`, `TryGetFromQuery<T>` | Limit lookup to one source. Runtime `Type` overloads are also available. |

The runtime-type `Get(Type, name)` overload throws on missing data, unlike `Get<T>`. The [formatter](../../Aurila/Models/Navigation/RouteValueFormatter.cs) writes booleans in lowercase, `DateOnly` as `yyyy-MM-dd`, `TimeOnly` as `HH:mm:ss` and `DateTime` in round-trip format. Conversion of nonempty text uses the destination type's invariant string converter. For an empty value, strings stay empty, nullable values become null and non-nullable structs receive their default.

## Navigator and lifecycle

Use [the navigator operations table](../navigation.md#navigator-operations) for overload order and history choices. The host, [AuNavHost](AuNavHost.md), implements both `INavigator` and `INavigationDriver`. A typical operation proceeds as follows.

1. A component resolves a destination. The host separates the typed state payload into [entry or memory state](../navigation-state.md) and checks whether a retained destination already has a reusable entry.
2. The host requests a history change. For a cancelable operation the ledger can ask the driver to `ConfirmLeaveAsync` before committing. [Registered guards](../navigation-guards.md) participate when armed.
3. The driver processes an observation against the current snapshot. `NavKind` describes the browser action. `NavigateObservation.ResolveIntent` maps traversal offsets of −1 and +1 to Back and Forward, and other traversals to Jump. The host can recognize a same-entry, same-type rebind.
4. The host binds parameters and renders the destination. It raises `Navigated` with `NavigatedEventArgs.CurrentPageType` and `CurrentRoute`. A ledger `SnapshotChanged` notification describes history data and does not guarantee that the page has rendered.

## Inspect history and test it

`NavSnapshot.Entries` and `CurrentIndex` describe the addressable history. `Current` can be null. `Find(key)` looks up an entry. Each `NavEntryRef` has a slot `Key`, an `Id`, `Index`, absolute `Url`, optional app `Path` and JSON `State`. `IsAppEntry` means `Path` is available.

`NavigateAsync(url, options)` defaults to a push. `NavigateOptions` distinguishes history policy, stored `State` and transient `Info`. `TraverseToAsync(key)`, `BackAsync()` and `ForwardAsync()` move through entries. Check `NavResult.Committed`, `IsAborted`, `ErrorName` and `ErrorMessage`. `UpdateStateAsync` writes current-entry state and `RefreshAsync` reads a fresh snapshot. The host manages driver attachment, activation and guard arming. Calling the low-level ledger directly from an ordinary page bypasses host logic such as typed payload handling.

Use this method in a test class with a reference to Aurila.

```csharp
using Aurila.Models.Navigation;
using Aurila.Services.Navigation;

public static class HistoryCheck
{
    public static async Task RunAsync()
    {
        await using var ledger = new InMemoryNavigationLedger("/");
        await ledger.NavigateAsync("/books/1");
        var first = ledger.Snapshot.Current!;

        await ledger.NavigateAsync("/books/1?view=notes", NavigateOptions.Replace);
        var edited = ledger.Snapshot.Current!;
        if (first.Key != edited.Key || first.Id == edited.Id)
            throw new InvalidOperationException("Expected the same slot with a new ID.");

        await ledger.BackAsync();
        if (ledger.Snapshot.Current?.Path != "/" || !ledger.CanGoForward)
            throw new InvalidOperationException("Expected a return to the catalog.");

        await ledger.NavigateAsync("/books/2");
        if (ledger.CanGoForward)
            throw new InvalidOperationException("A new branch should drop forward history.");
    }
}
```

The [in-memory implementation](../../Aurila/Services/Navigation/InMemoryNavigationLedger.cs) exposes `Log`, `IsActive` and `IsGuardArmed`. It updates snapshots without emulating browser events. A host integration test must also deliver driver observations. Mount the host with a test ledger directly when testing this way. `AurilaApp` initializes the concrete JS ledger for browser use. Test real Back behavior, native click handling and close requests in the target browsers.
