[Reference](README.md) / Input · [Source](../../Aurila/Components/Input/AuChipSelect.cs)

# AuChipSelect

Choose visible options or turn each into a link.

`Aurila.Components.Input.AuChipSelect<TValue>`

```razor
<AuChipSelect TValue="string" Items="_tags"
              SelectionMode="SelectionMode.Multiple" @bind-SelectedItems="_selected">
    <ItemTemplateWithSelected>
        @context.Item @(context.Selected ? "✓" : "")
    </ItemTemplateWithSelected>
</AuChipSelect>

@code {
    private readonly string[] _tags = ["Audio", "Print", "Digital"];
    private IReadOnlyCollection<string> _selected = [];
}
```

## Rendering and behavior

`div.au-chip-select` adds one of `au-chip-select--single`, `au-chip-select--single-toggle` or `au-chip-select--multiple`. Each [AuChip](AuChip.md) gets `au-chip-select__item` and selection classes.

Both single modes compare `Value` to the item. Multiple compares `SelectedItems`. A normal click reports the clicked `ValueChanged` first, even in multiple mode. `SelectedItemsChanged` receives a singleton, a toggled collection, or an empty collection for a repeated single-toggle selection. To clear the single highlight, set `Value` accordingly in the parent. `Disabled` is forwarded to chips. `ReadOnly` alone does not block them. See [URL-backed filters](../navigation.md). The item itself is used as the render key. Supply distinct options.

Registers with `AuForm`. `NotifyValueChange` proposes edits. `InvokeValidate()` returns `Task<bool>`. `FocusAsync()` and `BlurAsync()` need a captured focusable element. The root gets `au-input`, `au-input--disabled`, `au-input--readonly` and `au-input--has-value` as applicable. A non-null Boolean counts even when false. Bound validation adds `au-input__validation-valid` or `au-input__validation-invalid`. See [input flow](../forms.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<TValue>?` | — | Options or pages in display order. |
| `ItemTemplateWithSelected` | `RenderFragment<(TValue Item, bool Selected)>?` | — | Highest-priority template with item and selection flag. |
| `ItemTemplate` | `RenderFragment<TValue>?` | — | Content for each item. |
| `GetItemTarget` | `Func<TValue, NavTarget>?` | — | Return a navigation target per chip. |
| `EmptyTemplate` | `RenderFragment?` | — | Shown for an empty collection. |
| `ToStringFunc` | `Func<TValue?, string>?` | — | Text conversion when no template applies. |
| `SelectedItems` | `IReadOnlyCollection<TValue>` | `[]` | Multiple-selection collection. |
| `SelectedItemsChanged` | `EventCallback<IReadOnlyCollection<TValue>>` | — | Receives the new collection after a toggle. |
| `SelectionMode` | `SelectionMode` | `Single` | Select one, toggle one or select several. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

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
| `Appearance` | `IAppearance<AuChipSelect<TValue>>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
