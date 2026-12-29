[Documentation](README.md) / Forms and input

# Edit, validate and submit values

Place `DisplayNameEditor.razor` beside `App.razor` in the [starter app](getting-started.md). Replace the counter inside `AurilaApp` with `<DisplayNameEditor />`. The parent owns the current value, the validation result and the last saved value.

```razor
@using Ocluse.LiquidSnow.Validations

<AuForm Context="form" Submitted="Save">
    <AuColumn Padding="16" Gap="12">
        <AuTextBox @bind-Value="_name"
                   @bind-Validation="_validation"
                   Validate="CheckName"
                   Disabled="@form.Disabled"
                   UpdateTrigger="UpdateTrigger.OnInput"
                   OnReturn="@(() => form.Submit())">
            <Header>Display name</Header>
        </AuTextBox>
        <AuButton Disabled="@form.Disabled"
                  Clicked="@(() => form.Submit())">Save</AuButton>
        @if (_savedName is not null)
        {
            <AuText>Saved as @_savedName</AuText>
        }
    </AuColumn>
</AuForm>

@code {
    private string? _name;
    private string? _savedName;
    private ValidationResult? _validation;

    private static Task<ValidationResult> CheckName(string? name)
        => Task.FromResult(string.IsNullOrWhiteSpace(name)
            ? ValidationResult.NotValid("Enter a display name.")
            : ValidationResult.ValidResult);

    private void Save() => _savedName = _name?.Trim();
}
```

Try an empty submission, then enter a name and press Enter. You should see the saved value. Clear it and submit again. The validation message should return and the last successful save should remain.

## Two distinct bindings

`@bind-Value` expands to `Value` and `ValueChanged`. The callback proposes a new value. Your component decides what to feed back. `@bind-Validation` does the same for the result of `Validate`. The returned result controls whether submission succeeds. Binding it also lets the input render its validation state.

Use `@bind-Value:get` and `@bind-Value:set` when the parent should normalize or reject an edit. This example stores a short code in uppercase.

```razor
<AuTextBox @bind-Value:get="_code" @bind-Value:set="Accept"
           UpdateTrigger="UpdateTrigger.OnInput">
    <Header>Reference</Header>
    <Prefix>#</Prefix>
    <Suffix>@_code.Length / 8</Suffix>
</AuTextBox>

@code {
    private string _code = "";
    private void Accept(string? value)
    {
        string text = value?.ToUpperInvariant() ?? "";
        _code = text[..Math.Min(text.Length, 8)];
    }
}
```

[AuTextBox](reference/AuTextBox.md) and its single-line picker siblings use `UpdateTrigger.OnChange` by default. Choose `OnInput` to keep the parent up to date during typing, particularly if `OnReturn` submits before focus leaves the input. On Enter or numpad Enter the callback precedes `OnKeyDown`.

## From edit to validation

[AuInputBase](reference/bases.md#auinputbase) distinguishes these points. The flow parameters accept LiquidSnow `DataFlow<T>` objects from `Ocluse.LiquidSnow.Data`.

| Stage | Observable behavior |
| --- | --- |
| User proposes an edit | `NotifyValueChange` awaits `ValueChanged`, marks a pending edit and emits the proposal through `UnmanagedValueFlow`. |
| Changed value comes back through parameters after an edit | The control emits `ValueFlow` and invokes validation. Assigning the same value need not trigger this stage. |
| Validation runs | A supplied `Validate` returns `Task<ValidationResult>`. The result goes to `ValidationChanged`. |
| Supplied validator passes | `ValidatedValueFlow` emits the accepted value. No validator means a successful check without this emission. |

`InvokeValidate()` is also callable through a component reference and returns `Task<bool>`. For remote availability checks, a debounced consumer of `ValidatedValueFlow` can update a spinner or hint. Cancel or ignore stale responses. A background flow does not hold submission open. Await mandatory checks in the validator or the save operation itself.

## How submission works

[AuForm](reference/AuForm.md) cascades an `IForm` and passes `FormContext` to the child fragment. `Context="form"` names that variable. It has `Enabled`, `Disabled` and a `Submit` delegate. `AuButton Submit="true"` sets an HTML button type. `AuForm` emits no native form element, so invoke `form.Submit()` from actions and Enter handlers.

1. Inputs and native clickable components register when initialized and unregister on disposal. `OnStart` runs during initialization. Use `form.Disabled` for dependent actions while starting or submitting.
2. Submission saves the previous disabled flags, disables controls and awaits registered validators. Even controls previously disabled can be part of validation.
3. On success the form awaits `Submitted`. For an exception from that callback, `SubmissionError` can return true to consume it. Unhandled errors propagate. Validator exceptions are outside this callback handler.
4. A finally block restores previous disabled states. A cascading [IExecutor](../Aurila/Contracts/Input/IExecutor.cs) can wrap execution and receive collected validation failures.

## Field markup

A field renders a wrapper with `au-input au-field` and component-specific classes. A static `au-field__header.static` precedes `au-field__content`. With a [provider](styling.md) specifying `FieldHeaderStyle.Floating`, `au-field__header.floating` goes inside the content after the editor. Prefix and suffix have their own wrappers. Header is visual content. Check the accessible name of the actual editor, especially when building a custom field.

| Condition | Root class |
| --- | --- |
| Header supplied | `au-field-input--has-header` |
| Prefix or suffix supplied | `au-field--has-prefix` or `au-field--has-suffix` |
| Nonempty placeholder | `au-field--has-placeholder` |
| Nonempty string or non-null value, even false or zero | `au-input--has-value` |
| Validation present | `au-input__validation-valid` or `au-input__validation-invalid` |
| Disabled or read-only | `au-input--disabled` or `au-input--readonly` |

A nonempty validation message produces `au-field__validation-label` after the content. The default has `role="alert"`. If supplying `ValidationLabel`, include any announcement behavior you need. A custom label still needs a message to appear. Checkboxes have a separate label renderer. For switches, calendar and chip groups provide extra feedback outside the control if needed.

## Multiline keyboard behavior

[AuTextField](reference/AuTextField.md) uses a textarea with JS sizing. The linked example provides both keyboard submission and a visible Send button.

| `EnterBehavior` | Enter | Enter with configured modifier |
| --- | --- | --- |
| `NewLine` (default) | Newline | Newline |
| `SubmitUnlessModified` | Submit | Newline |
| `SubmitWhenModified` | Newline | Submit |

Set `EnterModifier` to `Shift` (default), `Control`, `Alt`, `Meta` or `ControlOrMeta`. `VirtualEnterBehavior` defaults to `FollowUnmodifiedEnter`. Override with `NewLine` or `Submit` for software keyboards. Supply `Submitted` to receive the text. The field does not clear itself. With `DeferExternalUpdatesWhileFocused` true, parent replacements wait while focused or composing. Set false for a composer that should empty immediately after a send.

```razor
<AuTextField @ref="_editor" @bind-Value="_message" InputAttributes="_attrs"
             MinLines="2" MaxLines="5" />
<AuButton Clicked="@(() => _editor!.FocusAsync())">Continue writing</AuButton>

@code {
    private string? _message;
    private AuTextField? _editor;
    private readonly Dictionary<string, object> _attrs = new()
    {
        ["aria-label"] = "Message", ["maxlength"] = 500
    };
}
```

Generated keyboard hints can include `enterkeyhint` and `aria-keyshortcuts`. `InputAttributes` and then `InputAttributesBuilder` customize the textarea dictionary. The renderer writes rows, placeholder and disabled/read-only flags separately. `AdditionalAttributes` applies to the outer field.

## Choose a value type

| Task | Control | Binding |
| --- | --- | --- |
| Email, password, search | [AuTextBox](reference/AuTextBox.md) | `string?` with `Keyboard` |
| Bounded numeric input | [AuNumberPicker](reference/AuNumberPicker.md) | Non-nullable numeric `TValue` with `Min` and `Max` |
| Day, time, or local timestamp | [AuDatePicker](reference/AuDatePicker.md), [AuTimePicker](reference/AuTimePicker.md), [AuDateTimePicker](reference/AuDateTimePicker.md) | `DateOnly?`, `TimeOnly?`, `DateTimeOffset?` respectively |
| Custom calendar | [AuCalendar](reference/AuCalendar.md) | Bind `Value` for the day and `State` for the view. |
| One option from a popup | [AuDropdown](reference/AuDropdown.md) | `Value`. Use nullable values to represent clearing. |
| Visible choices | [AuChipSelect](reference/AuChipSelect.md) | `Value` for single, `SelectedItems` for multiple. |
| Boolean | [AuCheckBox](reference/AuCheckBox.md) or [AuSwitch](reference/AuSwitch.md) | `bool`. The checkbox has a native input. |

Source includes [form submission](../Aurila/Components/Input/AuForm.cs), [input notifications](../Aurila/Components/Input/AuInputBase.cs) and [field rendering](../Aurila/Components/Input/Internal/FieldRenderingUtility.cs).
