[Documentation](README.md) / Getting started

# Build your first screen

Start with a standalone .NET 10 Blazor WebAssembly app. You'll build a counter with Aurila's functional CSS and a little application styling. Then you can replace it with a [routed catalog](navigation.md). No appearance package is required.

## Reference the library

From this repository's root, create a sibling project using the .NET 10 SDK.

```sh
dotnet new blazorwasm -n AurilaDemo -o ../AurilaDemo -f net10.0
dotnet add ../AurilaDemo/AurilaDemo.csproj reference Aurila/Aurila.csproj Aurila.Web/Aurila.Web.csproj
```

If using packages in an existing project, reference compatible previews of `Aurila` and `Aurila.Web` instead of adding the project references. These guides track the source in this checkout. The web package is optional for the counter. It supplies [programmatic new-tab opening](web.md).

## Register services

Replace `AurilaDemo/Program.cs`. Keep the template's additional service registrations if your own app uses them.

```csharp
using Aurila;
using Aurila.Web;
using AurilaDemo;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddAurila();
builder.Services.AddAurilaWeb();

await builder.Build().RunAsync();
```

`AddAurila()` registers scoped JavaScript interop, an image loader and the browser navigation ledger. Route lookup, URL generation and page parameter metadata are singleton services. It uses `TryAdd` so you can register a replacement such as an `IImageLoader` first. `AddAurilaRouting` is a separate configuration step when you have routes.

## Load the core styles

In `wwwroot/index.html` put this in the head before the application's stylesheet. Keep the base URL, host element and Blazor startup script. For a clean example remove the template's Bootstrap stylesheet if you don't use it.

```html
<link rel="stylesheet" href="_content/Aurila/aurila.css" />
```

Core supplies behavior such as flex rows, stacking, scrolling and modal positioning. App colors, typography, scaffold placement and page transitions are yours to style. JavaScript modules load on demand. There is no separate script tag for either library.

## Import the namespaces

Append these imports to the root `_Imports.razor`, omitting any already present. Only the first few are needed for the counter. The other guides and reference samples assume this list.

```razor
@using Microsoft.AspNetCore.Components
@using Microsoft.AspNetCore.Components.Web
@using Aurila
@using Aurila.Components
@using Aurila.Components.Controls
@using Aurila.Components.Input
@using Aurila.Components.Layout
@using Aurila.Components.Modals
@using Aurila.Components.Navigation
@using Aurila.Contracts
@using Aurila.Contracts.Navigation
@using Aurila.Design.Layout
@using Aurila.Design.Modifiers
@using Aurila.Design.Shapes
@using Aurila.Enums
@using Aurila.Enums.Input
@using Aurila.Enums.Layout
@using Aurila.Enums.Navigation
@using Aurila.Models
@using Aurila.Models.Input
@using Aurila.Models.Layout
@using Aurila.Models.Navigation
```

## Render the app

Replace `App.razor`. The example owns the root and replaces the template's router. No `@page` directive is needed.

```razor
<AurilaApp>
    <AuColumn Padding="24" Gap="12" HorizontalAlignment="Alignment.Start">
        <AuText>Count: @_count</AuText>
        <AuButton Class="counter-action" Width="180" Clicked="Increment">Add one</AuButton>
    </AuColumn>
</AurilaApp>

@code {
    private int _count;
    private void Increment() => _count++;
}
```

Append the following to `wwwroot/css/app.css`.

```css
.counter-action {
    background: #23488c;
    color: white;
    padding: .75rem 1rem;
    border: 0;
    border-radius: .5rem;
}
.counter-action:focus-visible { outline: 3px solid #c06414; outline-offset: 3px; }
```

Run `dotnet run --project ../AurilaDemo` from the repository root. Open the printed URL and activate **Add one** twice. The count should reach 2. Inspect the button to see `width: 180px` and the generated classes alongside `counter-action`.

[AurilaApp](reference/AurilaApp.md) initializes the browser ledger before rendering its children and provides an appearance scope. Use an interactive browser environment with JS available at initialization. For a few controls inside an existing router, you can render the controls directly or use [AuAppearanceScope](reference/AuAppearanceScope.md) alone. Use a single owner for browser navigation.

If rows appear unarranged or the screen stays blank, inspect the network requests for the CSS and JS modules. See [browser troubleshooting](web.md). Continue with [layout and buttons](layout-and-buttons.md) or [navigation](navigation.md).
