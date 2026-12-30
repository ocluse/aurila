[Reference](README.md) / Input · [Source](../../Aurila/Components/Input/AuSwitch.cs)

# AuSwitch

Toggle a Boolean from a clickable switch surface.

`Aurila.Components.Input.AuSwitch`

```razor
<AuSwitch @bind-Value="_dark">Dark mode</AuSwitch>
@code { private bool _dark; }
```

## Rendering and behavior

The `div.au-switch` adds `au-switch--checked` only for true. Inside it, `label.au-switch__content` wraps `span.au-switch__content__slider`. Child content follows the label. Disabled and read-only both suppress clicks. There is no native input, keyboard handler or built-in switch role. Use [AuCheckBox](AuCheckBox.md) when you need a native keyboard control.

Registers with `AuForm`. `NotifyValueChange` proposes edits. `InvokeValidate()` returns `Task<bool>`. `FocusAsync()` and `BlurAsync()` need a captured focusable element. The root gets `au-input`, `au-input--disabled`, `au-input--readonly` and `au-input--has-value` as applicable. A non-null Boolean counts even when false. Bound validation adds `au-input__validation-valid` or `au-input__validation-invalid`. See [input flow](../forms.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

### From [AuInputBase](bases.md#auinputbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ValidationLabel` | `RenderFragment<ValidationResult?>?` | — | Custom message template. Fields pass the validation result. |
| `Value` | `bool` | `false` | Current controlled value. Bind to accept changes. |
| `ValueChanged` | `EventCallback<bool>` | — | Proposed input value sent to the owner. |
| `Validation` | `ValidationResult?` | — | Result used for validation classes and field feedback. |
| `ValidationChanged` | `EventCallback<ValidationResult?>` | — | Receives the result returned by `Validate`. |
| `Validate` | `Func<bool, Task<ValidationResult>>?` | — | Async local check invoked for accepted edits and form validation. |
| `ValueFlow` | `DataFlow<bool>?` | — | LiquidSnow flow for a changed value accepted back from the parent. |
| `UnmanagedValueFlow` | `DataFlow<bool>?` | — | Receives the proposed edit after `ValueChanged`. |
| `ValidatedValueFlow` | `DataFlow<bool>?` | — | Receives the current value when a supplied validator succeeds. |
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
| `Appearance` | `IAppearance<AuSwitch>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
