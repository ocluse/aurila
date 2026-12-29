[Reference](README.md) / Input · [Source](../../Aurila/Components/Input/AuCalendar.cs)

# AuCalendar

Select a date while controlling the visible month, year and view separately.

`Aurila.Components.Input.AuCalendar`

```razor
<AuCalendar @bind-Value="_date" @bind-State="_view"
            IsDateDisabled="@(day => day.DayOfWeek == DayOfWeek.Sunday)">
    <HeaderContent>
        <AuButton Clicked="@(() => _view = _view.AddMonths(-1))">Previous</AuButton>
        <AuButton Clicked="@(() => _view = _view.WithViewMode(CalendarViewMode.Years))">
            @context.Month / @context.Year
        </AuButton>
        <AuButton Clicked="@(() => _view = _view.AddMonths(1))">Next</AuButton>
    </HeaderContent>
</AuCalendar>

@code {
    private DateOnly? _date;
    private CalendarState _view = CalendarState.Current;
}
```

## Rendering and behavior

`Value` drives selection. `State` controls `Today`, `FirstDayOfWeek`, `Month`, `Year`, `ViewMode`, `Min` and `Max`. A year opens months and a month opens days through `StateChanged`. Day clicks propose values. `SameDateClick` determines what a repeated date does. `GetCalendarWeeksView(month, year, firstDayOfWeek)` returns the visible start, end and week count.

Inside `.au-calendar__view`, use `au-calendar__header`, `au-calendar__body` and `au-calendar__footer`. The items region adds `au-calendar__days`, `au-calendar__months` or `au-calendar__years`. Each button has `au-calendar__item` and a specific class such as `au-calendar__day`. Both can acquire `--today`, `--selected`, `--outside` and `--disabled` independently. Style combinations explicitly, for example `.au-calendar__day--today.au-calendar__day--selected`. Days outside the visible month can still be selected within bounds. Read-only prevents day selection while allowing view changes. Disabled and out-of-bounds cells get native disabled buttons. Day headings use `au-calendar__day-label` and the extra prefix `au--calendar__day-label-`.

Weekday selectors use a three-letter suffix, for example `au--calendar__day-label-mon` on the heading and `au-calendar__day-mon` on Monday buttons. The root has `role="application"` and the body is a grid. Cell buttons expose `role="gridcell"`, `aria-label` and `aria-selected`. Today also receives `aria-current="date"` in day view.

Registers with `AuForm`. `NotifyValueChange` proposes edits. `InvokeValidate()` returns `Task<bool>`. `FocusAsync()` and `BlurAsync()` need a captured focusable element. The root gets `au-input`, `au-input--disabled`, `au-input--readonly` and `au-input--has-value` as applicable. A non-null Boolean counts even when false. Bound validation adds `au-input__validation-valid` or `au-input__validation-invalid`. See [input flow](../forms.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `State` | `CalendarState` | `CalendarState.Current` | Visible view, first weekday, today and optional bounds. |
| `StateChanged` | `EventCallback<CalendarState>` | — | Receives a proposed calendar view. |
| `HeaderContent` | `RenderFragment<CalendarState>?` | — | Header template receiving the displayed calendar state. |
| `FooterContent` | `RenderFragment<CalendarState>?` | — | Footer template receiving the displayed calendar state. |
| `BuildDayClassFunc` | `Action<ClassBuilder, CalendarState, DateOnly>?` | — | Append classes using the displayed view and full date. |
| `DayLabelContent` | `RenderFragment<DayOfWeek>?` | — | Override the weekday heading. |
| `LabelFormat` | `DayLabelFormat` | `DayLabelFormat.Abbreviated` | Weekday names, from `Single` to `Full`. |
| `DayContent` | `RenderFragment<DateOnly>?` | — | Replace day text with a date template. |
| `DayDateFormat` | `string?` | — | Date format when no day template is supplied. |
| `BuildMonthClassFunc` | `Action<ClassBuilder, CalendarState, int, int>?` | — | Add classes using view, month and year. |
| `MonthContent` | `RenderFragment<(int Month, int Year)>?` | — | Month and year template. |
| `BuildYearClassFunc` | `Action<ClassBuilder, CalendarState, int>?` | — | Add classes using view and year. |
| `YearContent` | `RenderFragment<int>?` | — | Year template. |
| `SameDateClick` | `SameDateClickBehavior` | `SameDateClickBehavior.Toggle` | Toggle off, refire or ignore repeat selection. |
| `IsDateDisabled` | `Func<DateOnly, bool>?` | — | Return true to prevent choosing a day. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

### From [AuInputBase](bases.md#auinputbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ValidationLabel` | `RenderFragment<ValidationResult?>?` | — | Custom message template. Fields pass the validation result. |
| `Value` | `DateOnly?` | — | Current controlled value. Bind to accept changes. |
| `ValueChanged` | `EventCallback<DateOnly?>` | — | Proposed input value sent to the owner. |
| `Validation` | `ValidationResult?` | — | Result used for validation classes and field feedback. |
| `ValidationChanged` | `EventCallback<ValidationResult?>` | — | Receives the result returned by `Validate`. |
| `Validate` | `Func<DateOnly?, Task<ValidationResult>>?` | — | Async local check invoked for accepted edits and form validation. |
| `ValueFlow` | `DataFlow<DateOnly?>?` | — | LiquidSnow flow for a changed value accepted back from the parent. |
| `UnmanagedValueFlow` | `DataFlow<DateOnly?>?` | — | Receives the proposed edit after `ValueChanged`. |
| `ValidatedValueFlow` | `DataFlow<DateOnly?>?` | — | Receives the current value when a supplied validator succeeds. |
| `Disabled` | `bool` | `false` | Disable interaction. See the rendering notes for the affected element. |
| `ReadOnly` | `bool` | `false` | Request a non-editable control. Enforcement varies by renderer. |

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
| `Appearance` | `IAppearance<AuCalendar>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
