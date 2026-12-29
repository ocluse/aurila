[Reference](README.md) / Input · [Source](../../Aurila/Components/Input/AuTextField.cs)

# AuTextField

Compose multiline text with automatic sizing and separate Enter policies.

`Aurila.Components.Input.AuTextField`

```razor
<AuTextField @bind-Value="_draft" MinLines="2" MaxLines="6"
             DeferExternalUpdatesWhileFocused="false"
             EnterBehavior="TextEnterBehavior.SubmitUnlessModified"
             VirtualEnterBehavior="VirtualEnterBehavior.NewLine"
             Submitted="Send" />
<AuButton Clicked="@(() => Send(_draft))">Send</AuButton>

@code {
    private string? _draft;
    private void Send(string? value)
    {
        if (!string.IsNullOrWhiteSpace(value)) _draft = "";
    }
}
```

## Rendering and behavior

`au-text-field` wraps a `textarea`. JavaScript manages resizing, composing text, selection and focus. Min lines is at least one and max at least min. The sample clears immediately even while focused. Enter sends, Shift+Enter inserts a newline and a software keyboard can use the separate button. See [keyboard and attribute handling](../forms.md).

`div.au-field` gains `au-field-input--has-header`, `au-field--has-prefix`, `au-field--has-suffix` and `au-field--has-placeholder` according to supplied content and placeholder text. Inside `au-field__content`, `au-field__content__prefix` and `au-field__content__suffix` flank the editor. See [field markup](../forms.md).

Registers with `AuForm`. `NotifyValueChange` proposes edits. `InvokeValidate()` returns `Task<bool>`. `FocusAsync()` and `BlurAsync()` need a captured focusable element. The root gets `au-input`, `au-input--disabled`, `au-input--readonly` and `au-input--has-value` as applicable. A non-null Boolean counts even when false. Bound validation adds `au-input__validation-valid` or `au-input__validation-invalid`. See [input flow](../forms.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `MaxLines` | `int` | `4` | Maximum rows before internal scrolling. |
| `MinLines` | `int` | `1` | Minimum visible rows. |
| `DeferExternalUpdatesWhileFocused` | `bool` | `true` | Delay external text replacements while editing. |
| `EnterBehavior` | `TextEnterBehavior` | `TextEnterBehavior.NewLine` | Physical Enter policy. |
| `EnterModifier` | `KeyboardModifier` | `KeyboardModifier.Shift` | Modifier for the physical submit policy. |
| `VirtualEnterBehavior` | `VirtualEnterBehavior` | `VirtualEnterBehavior.FollowUnmodifiedEnter` | Software keyboard policy. |
| `Submitted` | `EventCallback<string?>` | — | Text at submission. Provide a handler to process it. |
| `InputAttributes` | `IReadOnlyDictionary<string, object>?` | — | Attributes for the textarea itself. |
| `InputAttributesBuilder` | `Action<IDictionary<string, object>>?` | — | Customize the textarea attribute dictionary. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

### From [AuFieldBase](bases.md#aufieldbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Header` | `RenderFragment?` | — | Field heading fragment. |
| `Prefix` | `RenderFragment?` | — | Content before the editor. |
| `Suffix` | `RenderFragment?` | — | Content after the editor. |
| `Placeholder` | `string?` | — | Hint text for an empty field. |

### From [AuInputBase](bases.md#auinputbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ValidationLabel` | `RenderFragment<ValidationResult?>?` | — | Custom message template. Fields pass the validation result. |
| `Value` | `string?` | — | Current controlled value. Bind to accept changes. |
| `ValueChanged` | `EventCallback<string?>` | — | Proposed input value sent to the owner. |
| `Validation` | `ValidationResult?` | — | Result used for validation classes and field feedback. |
| `ValidationChanged` | `EventCallback<ValidationResult?>` | — | Receives the result returned by `Validate`. |
| `Validate` | `Func<string?, Task<ValidationResult>>?` | — | Async local check invoked for accepted edits and form validation. |
| `ValueFlow` | `DataFlow<string?>?` | — | LiquidSnow flow for a changed value accepted back from the parent. |
| `UnmanagedValueFlow` | `DataFlow<string?>?` | — | Receives the proposed edit after `ValueChanged`. |
| `ValidatedValueFlow` | `DataFlow<string?>?` | — | Receives the current value when a supplied validator succeeds. |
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
| `Appearance` | `IAppearance<AuTextField>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
