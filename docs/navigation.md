[Documentation](README.md) / Navigation · [State and layouts](navigation-state.md) · [Guards](navigation-guards.md)

# Build a catalog with shareable filters

Start with the [WebAssembly starter](getting-started.md). This walkthrough gives each book two addresses, keeps filters in the URL, handles unknown paths and supports Back after a direct visit. Put the following files beside `App.razor` in `AurilaDemo`. Aurila owns these routes, so leave off Blazor's `@page` directives.

## 1. Register routes

Insert this in `Program.cs` after `AddAurila()` and before `builder.Build()`.

```csharp
builder.Services.AddAurilaRouting(routes =>
{
    routes.MapRoute<CatalogPage>("/");
    routes.MapRoute<BookPage>("/books/{id:int}", name: "number",
        argumentFactory: p => new BookKey(p.GetRequired<int>("id"), null));
    routes.MapRoute<BookPage>("/titles/{slug}", name: "title",
        argumentFactory: p => new BookKey(null, p.GetRequired("slug")));
    routes.MapFallbackRoute<MissingPage>();
});
```

Add `BookKey.cs`. This record is an application model. Both route factories construct the same type from different path values.

```csharp
namespace AurilaDemo;

public sealed record BookKey(int? Id, string? Slug);
```

Replace `App.razor`. [AurilaApp](reference/AurilaApp.md) waits for browser history initialization. [AuNavHost](reference/AuNavHost.md) resolves the current address and cascades `INavigator`. Start with zero transition delay while building the pages.

```razor
<AurilaApp>
    <AuNavHost StartPage="@typeof(CatalogPage)" TransitionDuration="0" />
</AurilaApp>
```

Add this to the app's **global** CSS now. Retained pages stay mounted. Core emits lifecycle classes and leaves page visibility to your CSS.

```css
.nav-host > .au-page--inactive { display: none; }
```

## 2. Put filters in the URL

Create `CatalogPage.razor`. Each chip builds a complete destination so changing format keeps the search term. The search writes its own query key and keeps the other keys.

```razor
@inherits AuPage
@implements ISingletonPage

<AuColumn Gap="12" Padding="16">
    <AuTextBox Placeholder="Search books" Keyboard="TextBoxKeyboard.Search"
               UpdateTrigger="UpdateTrigger.OnInput" @bind-Value="Search.Value" />
    <AuChipSelect TValue="string" Items="_formats" Value="Format.Value"
                  GetItemTarget="FilterTarget" />
    @foreach (var book in _books.Where(Matches))
    {
        <AuButton To="@(NavTarget.To<BookPage>(new { id = book.Id }))">
            @book.Title (@book.Format)
        </AuButton>
    }
    <AuButton To="@(NavTarget.To<BookPage>(new { slug = "night-sky" }, "title"))">
        Open by title
    </AuButton>
</AuColumn>

@code {
    [QueryParameter("q")] public QueryParam<string?> Search { get; } = new();
    [QueryParameter("format")] public QueryParam<string> Format { get; } = new("All");

    private record Book(int Id, string Title, string Format);
    private readonly string[] _formats = ["All", "Print", "Audio"];
    private readonly Book[] _books = [
        new(1, "Night Sky", "Print"), new(2, "Field Notes", "Audio")
    ];

    private bool Matches(Book book) =>
        (Format.Value == "All" || Format.Value == book.Format) &&
        book.Title.Contains(Search.Value ?? "", StringComparison.OrdinalIgnoreCase);

    private NavTarget FilterTarget(string format) =>
        NavTarget.To<CatalogPage>(new {
            q = Search.Value, format = format == "All" ? null : format
        });
}
```

[AuChipSelect](reference/AuChipSelect.md) renders links through `GetItemTarget`. There is no second `ValueChanged` handler navigating to the same place. The selected chip comes from the URL. With a second chip group, construct both targets with both current values, changing just the selected dimension. For a purely local view, bind `Value` or handle `Selected` and `Clicked` on [bottom navigation items](reference/AuBottomNavigation.md) instead.

## 3. Read the matching route

Create `BookPage.razor`. `Key` demonstrates a route factory result. `Id` and `Slug` show the equivalent direct path inputs. A real page can choose the representation that suits its loader.

```razor
@inherits AuPage

<AuColumn Gap="12" Padding="16">
    <AuText>Book @(Key?.Slug ?? Key?.Id?.ToString())</AuText>
    <AuText>Path id: @Id · Slug: @Slug · View: @(View ?? "summary")</AuText>
    @if (Nav.CanGoBack)
    {
        <AuButton Clicked="@(() => Nav.GoBack())">Back</AuButton>
    }
    else
    {
        <AuButton Replace="true" To="@(NavTarget.To<CatalogPage>())">Catalog</AuButton>
    }
</AuColumn>

@code {
    [Parameter, RouteArgument] public BookKey? Key { get; set; }
    [Parameter, RouteParameter("id")] public int? Id { get; set; }
    [Parameter, RouteParameter("slug")] public string? Slug { get; set; }
    [Parameter, QueryParameter("view")] public string? View { get; set; }
}
```

Create `MissingPage.razor`.

```razor
@inherits AuPage

<AuText>We couldn't find this page.</AuText>
<AuButton To="@(NavTarget.To<CatalogPage>())" Replace="true">Browse books</AuButton>
```

**Try it.** Enter `night`, choose Print, open the result and go Back. The search and format should match the URL again. Open `/titles/night-sky?view=notes` in a new tab and check the slug and view. Open `/books/abc` to exercise the fallback. Deployments must serve the app shell for deep links before any of this code can run.

## Route resolution and generation

Incoming routes are matched in registration order. Put fixed segments such as `/books/new` before broad `{slug}` patterns. Matching ignores case, accepts an optional trailing slash and decodes captures. If there is no match, the host tries `StartPage` at the root, then `MapFallbackRoute`. A fallback factory can read the query too. Supply an explicit fallback for unknown non-root addresses.

| Token | Accepted shape |
| --- | --- |
| `{slug}` | One nonempty segment |
| `{id:int}` | Digits, without a sign |
| `{id:guid}` | 36 hex or hyphen characters |
| `{flag:bool}` | true or false |
| `{day:date}` | `yyyy-MM-dd` |
| `{at:time}` | Hours and minutes, optional seconds and fraction |
| `{at:datetime}` | Date, T or space, hours and minutes, optional suffix |

Unknown constraints use the string pattern. A shape match can still fail conversion, for example an impossible date. Use `TryGetFromPath<T>` or `TryGetFromQuery<T>` for recoverable input. `GetRequired<T>` throws on missing or invalid data. The [formatter](../Aurila/Models/Navigation/RouteValueFormatter.cs) uses invariant conversions. A path and query key can have the same name. On `/books/12?id=30`, `[RouteParameter("id")]` receives 12 and `[QueryParameter("id")]` receives 30.

Outgoing generation selects a page type, optional route name and the first matching template with all required **keys**. Use non-null values that satisfy the constraints. Remaining non-null properties become escaped query pairs. Anonymous objects and dictionaries both work. A route name selects the template for generation and does not appear in the URL.

```csharp
var target = NavTarget.To<BookPage>(new { id = 12, view = "my notes" }, "number");
string url = Nav.GetUrl(target); // /books/12?view=my%20notes
Nav.Navigate(target);
```

`NavTarget.To(Type, routeValues, routeName)` supports runtime types. `NavTarget.ToUrl("/books/12")` or the implicit string conversion represents a literal address. In Razor use `To="@(...)"` for an expression. Use `Nav.TryGetUrl(target, out var url)` for optional destinations. `GetUrl` throws for an empty target, missing mapping or insufficient keys. Inject `IRouteGenerator` when you only need a URL outside the host. `IRouteRegistry.Match` exposes the matched page, argument and captured parameters.

## Navigator operations

See the [navigation API reference](reference/navigation-api.md) for the service contracts, route lookups, lifecycle events and history tests.

Pages inherit `Nav`. For child components under the host declare `[CascadingParameter] public INavigator Nav { get; set; } = default!;`. The host provides this context.

| Operation | Result |
| --- | --- |
| `Nav.Navigate<BookPage>(routeValues: new { id = 1 })` | Request a new history entry. |
| `Nav.Replace<CatalogPage>()` | Request replacement, useful for a redirect. See [retained-page reuse](navigation-state.md) for exceptions. |
| `Nav.Navigate(target, state)` or `Nav.Replace(target, state)` | Use an existing destination with an optional typed payload. |
| `Nav.GoBack()`, `Nav.GoForward()` | Traverse history. Check `CanGoBack` and `CanGoForward` first. |
| `Nav.UpdateUrl("/books/2?view=notes")` | Supply the whole route. Defaults to replace. |
| `Nav.SetQuery("view", "notes")` | Merge a key into the live route. Pass null to remove it. |
| `Nav.CurrentRoute`, `Nav.CurrentPageType` | Read the current app path and page type. |
| `Nav.Navigated` | Observe the resulting `CurrentRoute` and `CurrentPageType`, including rebinds. Unsubscribe on disposal. |
| `await Nav.PersistStateAsync()` | Capture declared [navigation state](navigation-state.md) for the current entry. |
| `Nav.AddGuard`, `Nav.RefreshGuards`, `Nav.RemoveGuard` | Manage [leave checks](navigation-guards.md). |

**Argument order matters.** `NavTarget.To<TPage>` takes route values first. `Nav.Navigate<TPage>` and `Nav.Replace<TPage>` take **state first**. Use named arguments. Navigation requests return void. Observe `Navigated` to act on the resulting route, as the operation can be blocked or fail.

## Query choices and history

- Use a normal `[Parameter, QueryParameter("q")]` property with a setter for read-only consumption. Absent or unconvertible data yields the property type's default.
- Use an initialized `[QueryParameter("q")] QueryParam<T>` to read and write. A getter alone suffices. Its `Default` becomes the fallback. Setting `Value` to that default removes the key. `IsDefault` reports equality. Setting a null-default string to the empty string can leave `?q=`. Normalize to null when you want removal.
- `Changed` is an `Action` raised for different values from local writes or URL reads. Initialize data from the current value as well, since the first binding happens before `OnInitializedInternal`. Unsubscribe in `Dispose(bool)`. Cancel stale requests when filters change.
- Holder writes batch on the next turn. Construct `new QueryParam<int>(1, NavHistory.Push)` for a history step per batch. If any write requests a push, the batch pushes. For continuous search, prefer the default replace. Chip links above make their own navigation requests independently of the holder's history setting.
- For an explicit multi-key operation, call `SetQuery` once. Both `SetQuery` and `UpdateUrl` take an optional `NavHistory`. A push creates a distinct history entry even if the page type stays the same.

```csharp
Nav.SetQuery(new Dictionary<string, string?>
{
    ["format"] = "Audio",
    ["q"] = null
}, NavHistory.Push);
```

Continue to [entry state, retained pages and shells](navigation-state.md) and [registration of navigation guards](navigation-guards.md). Source includes [routing options](../Aurila/Models/Navigation/AurilaRoutingOptions.cs), [route generation](../Aurila/Services/Navigation/RouteGenerator.cs), [query holders](../Aurila/Models/Navigation/QueryParam.cs) and [INavigator](../Aurila/Contracts/Navigation/INavigator.cs).
