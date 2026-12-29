[Reference](README.md) / Input · [Source](../../Aurila/Components/Input/AuDropdown.cs)

# AuDropdown

Select a single value using a native popover.

`Aurila.Components.Input.AuDropdown<TValue>`

```razor
<AuDropdown TValue="string" Items="_sizes" @bind-Value="_size"
            Placeholder="Choose size" ClearOnSimilar="true"
            OpenClass="expanded" ClosedClass="collapsed" ItemClass="size">
    <AdvancedItemTemplate>
        @context.Value @(context.Selected == true ? "✓" : "")
    </AdvancedItemTemplate>
</AuDropdown>

@code {
    private readonly string[] _sizes = ["Small", "Large"];
    private string? _size;
}
```

## Rendering and behavior

The `au-dropdown` field contains a clickable `div.input`. A null value shows `PlaceholderContent` or `span.placeholder`. Non-nullable value types have a real default such as 0. Use a nullable type for a distinct cleared state.

The `div.au-dropdown__popup` popover contains `div.au-dropdown__item` options. Equality adds the literal class `selected`. `AdvancedItemTemplate` takes priority over `ItemTemplate`, then the text conversion. Its `Selected` is null in the closed display and true or false for options. Browser toggle events update the supplied root open/closed classes, including light dismissal. Disabled or read-only suppresses opening and option clicks. This is custom markup without native select keyboard semantics. Supply distinct items because options are keyed by the item itself. The field sets a per-instance CSS `anchor-name` and the popup sets the corresponding `position-anchor`.

`div.au-field` gains `au-field-input--has-header`, `au-field--has-prefix`, `au-field--has-suffix` and `au-field--has-placeholder` according to supplied content and placeholder text. Inside `au-field__content`, `au-field__content__prefix` and `au-field__content__suffix` flank the editor. See [field markup](../forms.md).

Registers with `AuForm`. `NotifyValueChange` proposes edits. `InvokeValidate()` returns `Task<bool>`. `FocusAsync()` and `BlurAsync()` need a captured focusable element. The root gets `au-input`, `au-input--disabled`, `au-input--readonly` and `au-input--has-value` as applicable. A non-null Boolean counts even when false. Bound validation adds `au-input__validation-valid` or `au-input__validation-invalid`. See [input flow](../forms.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<TValue>?` | — | Options or pages in display order. |
| `ItemTemplate` | `RenderFragment<TValue>?` | — | Content for each option and the current value. |
| `AdvancedItemTemplate` | `RenderFragment<(TValue Value, bool? Selected)>?` | — | Receives value and nullable selected state. |
| `ClearOnSimilar` | `bool?` | — | True resets to default on choosing the current value again. |
| `OpenClass` | `string?` | — | Root class while the popover is open. |
| `ClosedClass` | `string?` | — | Root class when the popover is closed. |
| `ItemClass` | `string?` | — | Extra class on every option. |
| `PopoverClass` | `string?` | — | Extra class on the popup element. |
| `PlaceholderContent` | `RenderFragment?` | — | Empty display, preferred over placeholder text. |
| `ToStringFunc` | `Func<TValue?, string>?` | — | Text conversion when no template applies. |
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
| `Value` | `TValue?` | `default` | Current controlled value. Bind to accept changes. |
| `ValueChanged` | `EventCallback<TValue?>` | — | Proposed input value sent to the owner. |
| `Validation` | `ValidationResult?` | — | Result used for validation classes and field feedback. |
| `ValidationChanged` | `EventCallback<ValidationResult?>` | — | Receives the result returned by `Validate`. |
| `Validate` | `Func<TValue?, Task<ValidationResult>>?` | — | Async local check invoked for accepted edits and form validation. |
| `ValueFlow` | `DataFlow<TValue?>?` | — | LiquidSnow flow for a changed value accepted back from the parent. |
| `UnmanagedValueFlow` | `DataFlow<TValue?>?` | — | Receives the proposed edit after `ValueChanged`. |
| `ValidatedValueFlow` | `DataFlow<TValue?>?` | — | Receives the current value when a supplied validator succeeds. |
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
| `Appearance` | `IAppearance<AuDropdown<TValue>>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
