[Documentation](README.md) / Dialogs and feedback

# Confirm a choice and report the result

Use [AuDialog](reference/AuDialog.md) for a focused decision or [AuBottomSheet](reference/AuBottomSheet.md) for a draggable panel. Both are controlled by `Open`. The parent supplies a new value after the component requests a change through `OpenChanged`.

## Keep a draft until confirmation

The picker below separates three states. `_view` is the calendar viewport, `_draft` is the temporary selection and `_saved` is the accepted value. Put it inside the [starter app](getting-started.md).

```razor
<AuButton @ref="_opener" Clicked="Begin">Choose date</AuButton>
<AuText>@(_saved?.ToString("d") ?? "No date")</AuText>

<AuDialog Open="_open" OpenChanged="ChangeOpen" AdditionalAttributes="_label">
    <AuSurface Background="white" Color="#222" Padding="16" Shape="@(Shape.Rounded(12))">
        <h2 id="picker-title">Choose date</h2>
        <AuCalendar @bind-State="_view" @bind-Value="_draft">
            <HeaderContent>
                <AuButton Clicked="@(() => _view = _view.AddMonths(-1))">Previous</AuButton>
                @context.Month / @context.Year
                <AuButton Clicked="@(() => _view = _view.AddMonths(1))">Next</AuButton>
            </HeaderContent>
        </AuCalendar>
        <AuRow Gap="8">
            <AuButton Clicked="@(() => ChangeOpen(false))">Cancel</AuButton>
            <AuButton Clicked="Apply">Apply</AuButton>
        </AuRow>
    </AuSurface>
</AuDialog>
<AuSnackbarHost @ref="_host" />

@code {
    private readonly Dictionary<string, object> _label = new() { ["aria-labelledby"] = "picker-title" };
    private AuButton? _opener;
    private AuSnackbarHost? _host;
    private CalendarState _view = CalendarState.Current;
    private DateOnly? _saved, _draft;
    private bool _open;

    private void Begin()
    {
        _draft = _saved;
        _view = _saved is DateOnly day
            ? CalendarState.Current with { Month = day.Month, Year = day.Year }
            : CalendarState.Current;
        _open = true;
    }

    private async Task ChangeOpen(bool open)
    {
        _open = open;
        if (!open && _opener is not null) await _opener.FocusAsync();
    }

    private async Task Apply()
    {
        _saved = _draft;
        await ChangeOpen(false);
        _host?.ShowMessage("Date updated");
    }
}
```

Cancel and scrim dismissal leave the saved value unchanged. Selecting the same day again clears the draft by default. Use `SameDateClick="SameDateClickBehavior.Ignore"` if a repeated click should leave it selected. See [AuCalendar](reference/AuCalendar.md) for month and year views, limits and cell classes.

Add global styles for the panel and day grid. This example is scoped by a dialog descendant selector. Add a custom root class if you have other dialog calendars.

```css
.au-dialog .au-modal__scrim { background: rgb(0 0 0 / 40%); }
.au-dialog .au-modal__content-area { max-height: 85dvh; overflow: auto; }
.au-dialog .au-calendar__day-labels,
.au-dialog .au-calendar__week { display: grid; grid-template-columns: repeat(7, 1fr); }
.au-dialog .au-calendar__day--outside { opacity: .6; }
.au-dialog .au-calendar__day--selected { background: #164c65; color: white; }
.au-dialog.au-modal--closing .au-modal__content-area { animation: dismiss 300ms ease-in both; }
@keyframes dismiss { to { opacity: 0; transform: translateY(1rem); } }
```

## Modal lifecycle

- `@bind-Open="_open"` is the shortest wiring when the parent accepts every request. Use `Open` and `OpenChanged` separately for extra work like the focus restoration above.
- `ShowAsync()` and `HideAsync()` request changes through the same callback. Awaiting the callback does not signal animation completion or return a user decision.
- The `dialog.au-modal` element remains mounted. Opening installs a [close watcher](../Aurila/Scripts/modals/close-watcher.ts), sets the `open` attribute and adds `au-modal--opening`. A scrim click or supported platform close request calls `HideAsync`. The watcher has an Escape fallback.
- On close, `au-modal--closing` is present while the open attribute remains. The base animation waits 300ms each way. Avoid wrapping the component itself in `@if (_open)`, which would remove it immediately.
- A bottom sheet adds drag and snap behavior. Keep a visible dismissal action for non-touch users. The core renderer sets `aria-modal` and toggles the open attribute. Plan keyboard focus, focus containment and background interaction in your shell. Check that the dialog has a name and restore focus to a usable control after dismissal.

If building an awaitable confirmation wrapper, the application owns the pending result. Complete it once on OK, cancel, scrim dismissal or disposal. Handle overlapping requests explicitly. A [navigation guard](navigation-guards.md) can await the decision.

## Choose feedback by duration

| Need | Component | Behavior |
| --- | --- | --- |
| Persistent message with context | [AuAlertBox](reference/AuAlertBox.md) | Keep it in the layout until the condition changes. |
| Temporary acknowledgement | [AuSnackbarHost](reference/AuSnackbarHost.md) | Queue messages with `ShowMessage`. Await `ShowMessageAsync` only when work should wait for dismissal. |
| Work with an unknown end | [AuCircularProgress](reference/AuCircularProgress.md) | Omit `Progress` and provide status text. |
| Known completion | [AuCircularProgress](reference/AuCircularProgress.md) | Use a fraction such as `0.75` for 75%. |
| Media resolution or failure | [AuImage](reference/AuImage.md) | Use loading, error and placeholder slots. Browser load completion has its own `Loaded` callback. |

A snackbar host defaults to one visible message for four seconds. `MaxVisibleItems` sets concurrency. Put the host in the [scaffold slot](reference/AuScaffold.md) or a persistent shell if a navigation should leave the message visible. Important failures should also have a lasting, accessible explanation.
