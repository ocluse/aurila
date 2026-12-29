[Reference](README.md) / Input · [Source](../../Aurila/Components/Input/AuNumberPicker.cs)

# AuNumberPicker

Edit a non-nullable numeric struct implementing `INumber<TValue>`.

`Aurila.Components.Input.AuNumberPicker<TValue>`

```razor
<AuNumberPicker TValue="int" Min="1" Max="12" @bind-Value="_quantity" />
@code { private int _quantity = 1; }
```

## Rendering and behavior

Uses `type="number"`. The component converts using the current culture and clamps parsed values in C#. These bounds are not native `min` and `max` attributes. Its converter falls back to `Min` or default for blank text and retains the old value on failed parsing. Browser and Blazor input conversion can reject intermediate text before that step.

Adds `au-textbox-base` to the wrapper. Inside, `input.input` gets native `disabled` and `readonly` when requested. `OnChange` commits on change. `OnInput` updates during editing.

`div.au-field` gains `au-field-input--has-header`, `au-field--has-prefix`, `au-field--has-suffix` and `au-field--has-placeholder` according to supplied content and placeholder text. Inside `au-field__content`, `au-field__content__prefix` and `au-field__content__suffix` flank the editor. See [field markup](../forms.md).

Registers with `AuForm`. `NotifyValueChange` proposes edits. `InvokeValidate()` returns `Task<bool>`. `FocusAsync()` and `BlurAsync()` need a captured focusable element. The root gets `au-input`, `au-input--disabled`, `au-input--readonly` and `au-input--has-value` as applicable. A non-null Boolean counts even when false. Bound validation adds `au-input__validation-valid` or `au-input__validation-invalid`. See [input flow](../forms.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Min` | `TValue?` | `default` | Lower clamp on parsed numbers. |
| `Max` | `TValue?` | `default` | Upper clamp on parsed numbers. |

### From [AuTextBoxBase](bases.md#autextboxbase)

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `UpdateTrigger` | `UpdateTrigger` | `OnChange` | Choose `OnChange` or `OnInput`. |
| `OnKeyDown` | `EventCallback<KeyboardEventArgs>` | — | Key event raised after any Enter callback. |
| `OnReturn` | `EventCallback` | — | Enter or numpad Enter keydown. |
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
| `Value` | `TValue` | `default` | Current controlled value. Bind to accept changes. |
| `ValueChanged` | `EventCallback<TValue>` | — | Proposed input value sent to the owner. |
| `Validation` | `ValidationResult?` | — | Result used for validation classes and field feedback. |
| `ValidationChanged` | `EventCallback<ValidationResult?>` | — | Receives the result returned by `Validate`. |
| `Validate` | `Func<TValue, Task<ValidationResult>>?` | — | Async local check invoked for accepted edits and form validation. |
| `ValueFlow` | `DataFlow<TValue>?` | — | LiquidSnow flow for a changed value accepted back from the parent. |
| `UnmanagedValueFlow` | `DataFlow<TValue>?` | — | Receives the proposed edit after `ValueChanged`. |
| `ValidatedValueFlow` | `DataFlow<TValue>?` | — | Receives the current value when a supplied validator succeeds. |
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
| `Appearance` | `IAppearance<AuNumberPicker<TValue>>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
