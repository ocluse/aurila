[Documentation](README.md) / [Navigation](navigation.md) / Leave guards

# Protect an unsaved edit

**Register the guard with `Nav.AddGuard(this)`.** Implementing `INavigationGuard` only makes a component eligible. `RefreshGuards()` rechecks guards already in the host's list. It cannot discover an unregistered page.

Use a guard to ask about leaving a dirty editor. Save important work independently because some browser actions cannot be canceled.

## A complete editor

Add `routes.MapRoute<EditorPage>("/edit");` inside the [catalog's route configuration](navigation.md). Save the following as `EditorPage.razor`. Open `/edit` and follow the catalog link once before editing. Return, change the title and follow the same link again.

```razor
@inherits AuPage
@implements INavigationGuard
@inject Microsoft.JSInterop.IJSRuntime JS
@using Microsoft.JSInterop

<AuColumn Gap="12" Padding="16">
    <AuTextBox UpdateTrigger="UpdateTrigger.OnInput"
               Value="_draft" ValueChanged="Edit">
        <Header>Title</Header>
    </AuTextBox>
    <AuText>@(IsArmed ? "Unsaved changes" : "Up to date")</AuText>
    <AuButton Clicked="Save">Save locally</AuButton>
    <AuButton To="@(NavTarget.To<CatalogPage>())">Catalog</AuButton>
</AuColumn>

@code {
    private string _saved = "";
    private string _draft = "";

    public bool IsArmed => _draft != _saved;

    protected override void OnInitializedInternal() => Nav.AddGuard(this);

    private void Edit(string? text)
    {
        bool wasArmed = IsArmed;
        _draft = text ?? "";
        if (wasArmed != IsArmed) Nav.RefreshGuards();
    }

    private void Save()
    {
        _saved = _draft;
        Nav.RefreshGuards();
    }

    public async ValueTask<bool> CanLeaveAsync(NavigationLeaveContext context)
    {
        if (!context.CanBlock) return true;
        return await JS.InvokeAsync<bool>("confirm", "Leave and discard your edits?");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Nav.RemoveGuard(this);
        base.Dispose(disposing);
    }
}
```

The save button only moves the baseline in this component. In an application, update the baseline **after** the write succeeds. Cancel on the confirmation dialog should leave the edited value on screen. Saving or typing the original value disarms the guard.

## What the host checks

1. `AddGuard` registers the instance once and reevaluates the armed flag. `RemoveGuard` unregisters it and reevaluates. When the condition behind `IsArmed` changes in between, call `RefreshGuards`.
2. If any guard is armed, the browser integration requests confirmation for eligible operations. The host checks armed guards in registration order.
3. `CanLeaveAsync` returns true to permit or false to veto a blockable operation. The first effective veto stops the check. A thrown exception is logged and treated as permission. Handle expected failures explicitly.
4. When a traversal has already committed, the host may notify guards with `CanBlock == false`. A veto then has no effect. Skip the confirmation prompt in that case.

| Context member | Use |
| --- | --- |
| `CanBlock` | Whether this check can stop the navigation |
| `DestinationPath` | Destination when known. Allow for null. |
| `Intent` | Push, replace, back, forward, jump, reload or rebind |
| `UserInitiated` | Browser-reported origin of the action |

For an [AuDialog](feedback.md), return a task completed by the dialog choice, including scrim dismissal. Trigger a render when opening from a guard. Return the decision to the original operation. Starting a second navigation inside the check can prompt again.

## Retained pages and browser history

A registered guard belongs to the host. [Retained pages](navigation-state.md) can stay alive while hidden. For an editor that also implements `ISingletonPage`, add these overrides to the example so the inactive editor cannot block another page. Keep registration on initialization and cleanup on disposal too.

```csharp
protected override void OnSuspended() => Nav.RemoveGuard(this);
protected override void OnResumed() => Nav.AddGuard(this);
```

A retained editor also keeps its draft. If leaving should discard changes, reset the draft on a confirmed departure or keep the page non-retained.

Direct `SetQuery` requests carry a marker that skips the pre-navigation guard check. An in-place rebind also bypasses the post-commit leave check. `UpdateUrl` and query-holder batches use a different request path, so don't generalize that exemption to every URL write.

The History API fallback sees browser Back via a committed traversal. An app-issued Back can be checked earlier. Browser refresh, closing a tab and leaving the origin are not reliable opportunities for an asynchronous dialog. Persist declared state while the entry is current and use application storage for valuable work.

**If the prompt never appears**, check registration on the active host, the actual value of `IsArmed`, the refresh call, and whether `CanBlock` was true. Test an ordinary in-app link separately from the browser's Back button.

Source includes [INavigationGuard](../Aurila/Contracts/Navigation/INavigationGuard.cs), [the host](../Aurila/Components/Navigation/AuNavHost.cs) and [the History API fallback](../Aurila/Scripts/navigation/history-api-ledger.ts).
