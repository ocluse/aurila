[Reference](README.md) / Shared APIs

# Component base classes

Each table lists the parameters introduced at that layer. Follow the parent link for inherited parameters. Concrete reference pages combine all layers. See [building a control](../styling.md) for an example.

[AuControlBase](#aucontrolbase) · [AuInteractionBase](#auinteractionbase) · [AuClickableBase](#auclickablebase) · [AuButtonBase](#aubuttonbase) · [AuInteractiveContainerBase](#auinteractivecontainerbase) · [AuInteractiveLayoutBase](#auinteractivelayoutbase) · [AuInputBase](#auinputbase) · [AuFieldBase](#aufieldbase) · [AuTextBoxBase](#autextboxbase) · [AuFormControlBase](#auformcontrolbase) · [AuHorizontalPagerBase](#auhorizontalpagerbase) · [AuModalBase](#aumodalbase) · [AuPage](#aupage)

## AuControlBase

[`AuControlBase<TControl>`](../../Aurila/Components/AuControlBase.cs) extends `ComponentBase`.

The common styling and attribute pipeline. Use the concrete component as `TControl`. Override `BuildClass`, `BuildStyle` and `BuildAttributes` and render `GetAppliedAttributes()`. `AppearanceProvider` and `LayoutParent` cascade. `CallStateHasChanged()` requests a render and `CallStateHasChangedOnContextAsync()` dispatches one. See [custom controls](../styling.md).

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Class` | `string?` | — | Extra root classes appended to the generated classes. |
| `ClassBuilder` | `Action<ClassBuilder>?` | — | Final class callback. Use `AddIf` for conditional classes. |
| `Style` | `string?` | — | Inline CSS declarations merged after modifiers. |
| `StyleBuilder` | `Action<StyleBuilder>?` | — | Final style callback. Adding the same CSS key replaces its value. |
| `AdditionalAttributes` | `IReadOnlyDictionary<string, object>?` | — | Explicit root attribute dictionary. Entries can overwrite generated attributes. |
| `HtmlTitleAttr` | `string?` | — | Root HTML `title` attribute. |
| `HtmlIdAttr` | `string?` | — | Root HTML `id`. Choose a unique value. |
| `Appearance` | `IAppearance<TControl>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |

## AuInteractionBase

[`AuInteractionBase<TControl>`](../../Aurila/Components/Controls/AuInteractionBase.cs) extends [AuControlBase](#aucontrolbase).

`To` or `Clicked` activates a container. Native clickables are always interactive. Interactive roots add `au-clickable`, resolved enabled anchors add `au-clickable--link`, and disabled interactive roots add `au-clickable--disabled`. `FocusAsync()` and `BlurAsync()` operate on the captured root. [Click behavior](../layout-and-buttons.md) covers modified clicks and state.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `To` | `NavTarget` | `empty` | Page target or literal URL. Resolved by the cascading navigator. |
| `Replace` | `bool` | `false` | Replace the current entry on an ordinary internal activation. |
| `State` | `object?` | — | Optional navigation payload. A matching destination state property is required. |
| `GetState` | `Func<object?>?` | — | Called at navigation time after `Clicked`. Takes precedence over `State`. |
| `Clicked` | `EventCallback<MouseEventArgs>` | — | Mouse activation, awaited before internal navigation. |
| `StopPropagation` | `bool` | `false` | Stop the Blazor click from bubbling to an ancestor handler. |
| `Disabled` | `bool` | `false` | Disable interaction. See the rendering notes for the affected element. |
| `Target` | `string?` | — | Anchor browsing context such as `_blank`. |

## AuClickableBase

[`AuClickableBase<TControl>`](../../Aurila/Components/Controls/AuClickableBase.cs) extends [AuInteractionBase](#auinteractionbase).

Renders `button type="button" role="button"` by default or an anchor when enabled with a resolved URL. Disabled uses a native disabled button even with a destination. Registers with `AuForm`. Implement `BuildContent` and extend `BuildControlClass` for custom controls.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Submit` | `bool` | `false` | Set native button type to submit. Combining with a destination throws. |

## AuButtonBase

[`AuButtonBase<TControl>`](../../Aurila/Components/Controls/AuButtonBase.cs) extends [AuClickableBase](#auclickablebase).

Supplies the child fragment, dimensions and spacing for regular and icon buttons. Adds `au-button-base`. The six [size properties](../layout-and-buttons.md) accept numeric pixels, unit helpers and CSS expressions.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | **Editor required.** Content rendered inside the component. |
| `Padding`, `PaddingHorizontal`, `PaddingVertical`, `PaddingTop`, `PaddingBottom`, `PaddingRight`, `PaddingLeft` | `CssLength?` | — | Inside spacing. A side overrides its axis, which overrides the all-sides value. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |
| `Width` | `CssLength?` | — | Requested width. |
| `Height` | `CssLength?` | — | Requested height. |
| `MinWidth` | `CssLength?` | — | Lower bound on width. |
| `MaxWidth` | `CssLength?` | — | Upper bound on width. |
| `MinHeight` | `CssLength?` | — | Lower bound on height. |
| `MaxHeight` | `CssLength?` | — | Upper bound on height. |

## AuInteractiveContainerBase

[`AuInteractiveContainerBase<TControl>`](../../Aurila/Components/Layout/AuInteractiveContainerBase.cs) extends [AuInteractionBase](#auinteractionbase).

A passive `div` becomes `au-interactive-container` when clickable. Resolved enabled links use `a`. Other interactive containers get `role="button"` or `role="link"` and `tabindex="0"`. Disabled ones get `aria-disabled="true"` and `tabindex="-1"`. JavaScript handles Enter and button Space. Implement `BuildContainerContent`.

## AuInteractiveLayoutBase

[`AuInteractiveLayoutBase<TControl>`](../../Aurila/Components/Layout/AuInteractiveLayoutBase.cs) extends [AuInteractiveContainerBase](#auinteractivecontainerbase).

Renders `ChildContent` and supplies layout context for child alignment. Keep the cascade intact in custom layouts so `Modifier.Align` can find the parent.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |

## AuInputBase

[`AuInputBase<TControl, TValue>`](../../Aurila/Components/Input/AuInputBase.cs) extends [AuControlBase](#aucontrolbase).

Registers with `AuForm`. `NotifyValueChange` proposes edits. `InvokeValidate()` returns `Task<bool>`. `FocusAsync()` and `BlurAsync()` need a captured focusable element. The root gets `au-input`, `au-input--disabled`, `au-input--readonly` and `au-input--has-value` as applicable. A non-null Boolean counts even when false. Bound validation adds `au-input__validation-valid` or `au-input__validation-invalid`. See [input flow](../forms.md).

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

## AuFieldBase

[`AuFieldBase<TControl, TValue>`](../../Aurila/Components/Input/AuFieldBase.cs) extends [AuInputBase](#auinputbase).

`div.au-field` gains `au-field-input--has-header`, `au-field--has-prefix`, `au-field--has-suffix` and `au-field--has-placeholder` according to supplied content and placeholder text. Inside `au-field__content`, `au-field__content__prefix` and `au-field__content__suffix` flank the editor. See [field markup](../forms.md).

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Header` | `RenderFragment?` | — | Field heading fragment. |
| `Prefix` | `RenderFragment?` | — | Content before the editor. |
| `Suffix` | `RenderFragment?` | — | Content after the editor. |
| `Placeholder` | `string?` | — | Hint text for an empty field. |

## AuTextBoxBase

[`AuTextBoxBase<TControl, TValue>`](../../Aurila/Components/Input/AuTextBoxBase.cs) extends [AuFieldBase](#aufieldbase).

Adds `au-textbox-base` to the wrapper. Inside, `input.input` gets native `disabled` and `readonly` when requested. `OnChange` commits on change. `OnInput` updates during editing. A custom picker implements `GetInputType` and `GetValue` and can override `GetInputDisplayValue`.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `UpdateTrigger` | `UpdateTrigger` | `OnChange` | Choose `OnChange` or `OnInput`. |
| `OnKeyDown` | `EventCallback<KeyboardEventArgs>` | — | Key event raised after any Enter callback. |
| `OnReturn` | `EventCallback` | — | Enter or numpad Enter keydown. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |

## AuFormControlBase

[`AuFormControlBase<TControl>`](../../Aurila/Components/Input/AuFormControlBase.cs) extends [AuControlBase](#aucontrolbase).

A separate base for controls participating in form disabling. It registers on initialization and unregisters on disposal. For editable values with validation, derive from `AuInputBase`.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Disabled` | `bool` | `false` | Disable interaction. See the rendering notes for the affected element. |

## AuHorizontalPagerBase

[`AuHorizontalPagerBase<TControl>`](../../Aurila/Components/Layout/AuHorizontalPagerBase.cs) extends [AuControlBase](#aucontrolbase).

`div.au-horizontal-pager` uses horizontal scroll snap. Every `div.au-pager__page` receives `data-page-index`. If the parent declines an index change, the pager scrolls back. With `UserScrollEnabled="false"` drive the index programmatically. Implement page count and page content in a derived pager.

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `CurrentPage` | `int` | `0` | Zero-based controlled index. |
| `CurrentPageChanged` | `EventCallback<int>` | — | Proposed page after a scroll. |
| `UserScrollEnabled` | `bool` | `true` | Allow scrolling by the user. |
| `PageSpacing` | `CssLength?` | — | Gap between adjacent pages. |
| `ContentPadding` | `PaddingValues?` | — | Insets around pager content. |

## AuModalBase

[`AuModalBase<TControl>`](../../Aurila/Components/Modals/AuModalBase.cs) extends [AuControlBase](#aucontrolbase).

`dialog.au-modal` carries `aria-modal="true"` with `au-modal__scrim` and `au-modal__content-area`. `au-modal--opening` and `au-modal--closing` mark transitions. The `open` attribute stays during closing. `ShowAsync()` and `HideAsync()` request updates through `OpenChanged`. Bind `Open` to accept them. See [modal lifecycle](../feedback.md).

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
| `Open` | `bool` | `false` | Parent-owned visibility. |
| `OpenChanged` | `EventCallback<bool>` | — | Request to change visibility. Feed it back via binding. |

## AuPage

[`AuPage`](../../Aurila/Components/Navigation/AuPage.cs) extends `ComponentBase`.

Use `@inherits AuPage` for routed pages. The host supplies `Nav` and binds query holders before `OnInitializedInternal` and `OnParametersSetInternal`. See [lifetime and state](../navigation-state.md) for suspension, cancellation and disposal. Implementing `INavigationGuard` requires [explicit registration](../navigation-guards.md).

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `PageBindingContext` | `PageBindingContext?` | — | Host-supplied route values and query writer. |
