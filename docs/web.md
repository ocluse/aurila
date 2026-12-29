[Documentation](README.md) / Aurila.Web

# Browser integration and links

`Aurila.Web` supplies one public registration extension, `AddAurilaWeb()` in the `Aurila.Web` namespace. It registers the scoped `Aurila.Contracts.ILinkOpener` with a browser implementation. Register it alongside `AddAurila()` as shown in [getting started](getting-started.md). The navigation host, browser history, component interop and anchor handling live in core.

## Choose how to open a destination

| User intent | Technique |
| --- | --- |
| Navigate within the app | `To` inside [AuNavHost](reference/AuNavHost.md), or `Nav.Navigate` after an action |
| Offer a link that can be copied or opened with Ctrl/Cmd-click | A resolved `To` or a normal anchor with `href` |
| Always offer a new browsing context | An anchor with `target="_blank"` and `rel="noopener"` |
| Request a new tab from an action with a computed URL | Inject `ILinkOpener` and call `OpenInNewTabAsync` |

```razor
@inject ILinkOpener Links

<AuButton Clicked="LaunchHelp">Open help in a new tab</AuButton>
<a href="https://example.org/help" target="_blank" rel="noopener">Help</a>

@code {
    private async Task LaunchHelp()
        => await Links.OpenInNewTabAsync("https://example.org/help");
}
```

The method returns `ValueTask`. Null, empty or whitespace input throws `ArgumentException` (or its null subtype). The [implementation](../Aurila.Web/WebLinkOpener.cs) imports `./_content/Aurila.Web/aurila.web.js` lazily, caches the import task and invokes [openLinkInNewTab](../Aurila.Web/Scripts/index.ts). The helper calls `window.open(url, "_blank")`. It returns no window handle or success flag. Call it directly from a user action. The browser can choose a window or block the popup, particularly after a long asynchronous operation. Use trusted destinations and validate dynamic URLs in the application.

## How a click reaches the host

1. A clickable resolves `To` through its cascading `INavigator`. With an enabled, resolved destination the HTML includes a real `href`.
2. Core marks app links with `data-au-link`. For an ordinary internal click, the JS listener prevents the browser's default navigation and leaves the component to run `Clicked`, resolve state and navigate. For eligible unmarked anchors, the ledger can take over directly.
3. Modified clicks, non-primary clicks, downloads and other targets retain browser handling. A new tab can read the address but cannot depend on an in-memory state object. A component's `Clicked` handler can still run on a modified click, so avoid putting essential navigation data or irreversible side effects there.

An absolute URL on a clickable is treated as leaving the app. Prefer rooted app paths and typed destinations for internal links. A plain external anchor works outside a navigation host.

## History backends

[AurilaApp](reference/AurilaApp.md) starts the [ledger selector](../Aurila/Scripts/navigation/navigation-ledger.ts). It uses the browser Navigation API where supported, with a History API fallback. The fallback tracks managed entries using browser history and session storage. A restored fallback session stays on that backend. Both expose a snapshot of entries and the current position to the host.

This difference matters for [guards](navigation-guards.md). A fallback browser Back can already be committed when observed. Test ordinary links, browser Back, app Back, refresh and direct deep links independently.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Cannot resolve `ILinkOpener` | Reference Aurila.Web and call `AddAurilaWeb()` in the running client. |
| Module import fails | Check the base URL and responses for `_content/Aurila/aurila.js` and, on first use, `_content/Aurila.Web/aurila.web.js`. A 200 response containing the HTML shell is also a failed module load. |
| A typed link becomes a button | Check the surrounding navigator, disabled state and `Nav.TryGetUrl`. |
| Deep links work only after visiting the root | Configure the web host to return the app shell for client routes while serving actual static assets. `MapFallbackRoute` runs after startup. |
| A new tab has no selected item | Encode its identity in the route or query. Recreate optional state when absent. |

See [registration](../Aurila.Web/ConfigureServices.cs), [the contract](../Aurila/Contracts/ILinkOpener.cs) and [core click handling](../Aurila/Scripts/navigation/navigation-ledger-base.ts).
