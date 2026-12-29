[Documentation](README.md) / Styling

# Style a component and extend the library

Core CSS provides functional layout and interaction rules. Your app can style state classes globally, attach an appearance to one component or supply a provider to a whole subtree. The [component reference](reference/README.md) identifies which element owns each class.

## Follow a state change into the DOM

```razor
<AuChip Class="filter" Selectable="true" Selected="_active"
        Clicked="@(() => _active = !_active)">Available</AuChip>

@code { private bool _active; }
```

When active, the enabled chip has the following essential markup. Attribute order is incidental.

```html
<button class="au-clickable au-chip au-chip--selected filter"
        role="button" type="button" aria-pressed="true">Available</button>
```

These global rules handle selection and focus without a separate class binding.

```css
.filter.au-chip { padding: .5rem 1rem; border: 1px solid #527087; border-radius: 2rem; }
.filter.au-chip--selected { color: white; background: #164c65; }
.filter.au-chip--disabled { opacity: .6; }
.filter:focus-visible { outline: 3px solid #bd630d; outline-offset: 2px; }
```

Turning selection off removes `au-chip--selected`. `Selectable` keeps `aria-pressed="false"`. With an enabled, resolved `To`, the chip becomes an anchor with `au-clickable--link` and selected links expose `aria-current="page"`. A selected disabled chip can carry both selection and disabled classes. Target the class when the visual style applies to either tag.

| You want to style | Selector | Why |
| --- | --- | --- |
| Invalid text input | `.au-input__validation-invalid input` | Validation class sits on the wrapper. |
| Checked checkbox mark | `.au-checkbox--checked .au-checkbox_content__checkmark` | The mark is a nested span. |
| Selected dropdown option | `.au-dropdown__item.selected` | This renderer uses a plain `selected` class. |
| Closing dialog panel | `.au-modal--closing .au-modal__content-area` | The dialog remains open during the exit animation. |
| Hidden retained page | `.nav-host > .au-page--inactive` | The component remains in the DOM. |

For isolated Razor CSS, put an HTML element you own around child controls and use a descendant selector such as `.filters ::deep .au-chip--selected`. In a global stylesheet use ordinary selectors.

## Where values come from

[AuControlBase](reference/bases.md#aucontrolbase) builds classes and inline styles separately.

1. Resolve explicit `Appearance` first, otherwise request the concrete component's appearance from the cascading provider.
2. Run component overrides. For example, [AuText](reference/AuText.md) incorporates its `TextStyle` here and then applies explicit typography.
3. Apply shared capabilities such as sizing, padding, margins, shapes and borders.
4. Apply modifiers in chain order.
5. Append `Class` and merge `Style`. Finally invoke `ClassBuilder` and `StyleBuilder` callbacks.

A `ClassBuilder` skips blank or duplicate entries. Later class names do not automatically win CSS conflicts. A `StyleBuilder` replaces values for identical keys. `Style` is parsed as semicolon-separated declarations, splitting each at the first colon. Use a builder for complex values. A later `width` leaves an earlier `flex-basis` in place.

```razor
<AuButton Width="240" Modifier="@(ModifierExtensions.Modify().FillMaxWidth(.5))"
          Class="order" ClassBuilder="@(b => b.AddIf(_urgent, "urgent"))"
          Style="width: 45%" StyleBuilder="@(b => b.Add("width", "40%"))">
    Order
</AuButton>

@code { private bool _urgent = true; }
```

Inspect the result. `width` finishes at 40%, but `flex-basis` is still 50%. In a row that basis can govern the visible width.

**Attributes have their own order.** Generated class, style, `HtmlTitleAttr` and `HtmlIdAttr` precede component attributes. `AdditionalAttributes` is an explicit dictionary and can replace those values, including the entire `class` or `style`. Attribute modifiers run next. A renderer can then remove inappropriate attributes or add native ones. For example, buttons drop anchor-only attributes. `AuTextField.InputAttributes` targets the textarea. `AuNavHost` uses a fixed wrapper instead of this pipeline.

## Compose modifiers

Start a fresh chain with `ModifierExtensions.Modify()` or `ModifierExtensions.Modifier`. With `@using static Aurila.Design.Modifiers.ModifierExtensions`, `Modifier.FillMaxWidth()` is a shorter form. The builder is mutable, so sharing a chain and appending to it also changes what other consumers use.

| Modifier | Effect |
| --- | --- |
| `FillMaxWidth(.5)`, `FillMaxHeight()`, `FillMaxSize()` | Fraction times 100%, border-box sizing, zero grow and shrink, matching flex basis. The default fraction is 1. |
| `Weight(2)` | Writes the CSS `flex` shorthand. Useful for proportional siblings. |
| `Padding(12)`, `Margin(horizontal: 8, vertical: 4)` | Set all, paired or named edges. Sets border-box sizing. |
| `Align(Alignment.End)` | Self alignment resolved against the cascading parent. See [placement](layout-and-buttons.md). |
| `Offset(4, -2)` | CSS translate. Replaces an existing transform with the same key. |
| `Color("navy")`, `Opacity(.8)` | Set foreground and opacity. |
| `Clickable(handler)` | Adds `onclick`, `au-clickable` and `au-clickable-modifier`. No automatic button semantics, keyboard bridge or link handling. Prefer `Clicked` on an interactive component. |

A custom modifier can supply any combination of `IClassModifier`, `IStyleModifier` and `IAttributeModifier`. Here an application defines a maximum reading width using a custom property. Add `ReadingWidth.cs` beside your starter components.

```csharp
using Aurila.Design;
using Aurila.Design.Modifiers;
using Aurila.Models;
using Microsoft.AspNetCore.Components;

namespace AurilaDemo;

public sealed class ReadingWidth(CssLength limit) : IClassModifier, IStyleModifier
{
    public void BuildClass(ComponentBase control, ClassBuilder builder)
        => builder.Add("reading-width");

    public void BuildStyle(ComponentBase control, StyleBuilder builder)
        => builder.Add("--reading-width", limit.ToString());
}
```

```razor
<AuColumn Modifier="@(ModifierExtensions.Modify().Add(new ReadingWidth(640)))">
    <AuText>Chapter one</AuText>
</AuColumn>
```

```css
.reading-width { width: 100%; max-width: var(--reading-width); margin-inline: auto; }
```

## Supply an appearance

An appearance can name classes, set declarations or inspect a component as it renders. This example registers a button appearance by concrete type. Save `ReadingAppearance.cs` beside the starter pages.

```csharp
using Aurila.Components.Controls;
using Aurila.Contracts;
using Aurila.Design.Appearance;
using Aurila.Enums.Input;

namespace AurilaDemo;

public sealed class ReadingAppearance : AppearanceProvider
{
    public ReadingAppearance()
    {
        RegisterAppearance<AuButton>(
            new SimpleStaticAppearance<AuButton>("padding: 8px 16px", "reading-action"));
    }

    public override FieldHeaderStyle HeaderStyle => FieldHeaderStyle.Static;
    public override IIconPainter IconPainter { get; } = new StrokePainter();

    private sealed class StrokePainter : IIconPainter
    {
        public void BuildAttributes(AuIcon icon, IDictionary<string, object> attributes)
            => attributes["stroke-linejoin"] = "round";
    }
}
```

```razor
@using Aurila.Design.Appearance

<AuAppearanceScope Provider="_appearance">
    <AuButton>Default action</AuButton>
    <AuButton Appearance="_quiet">Quiet action</AuButton>
</AuAppearanceScope>

@code {
    private readonly ReadingAppearance _appearance = new();
    private readonly SimpleStaticAppearance<AuButton> _quiet = new("padding: 4px", "quiet");
}
```

The first button gets `reading-action`. The second selects `_quiet` instead of merging both. For application-wide registration, add `builder.Services.AddSingleton<Aurila.Contracts.Design.Appearance.IAppearanceProvider, ReadingAppearance>();` in the starter. `AurilaApp` already opens a scope. Explicit scopes resolve their own provider or fall back to DI. Set `IsFixed="false"` if you will replace the provider.

Use `BuildingAppearanceBase<T>` for conditional output and `CompositeAppearance<T>` to combine appearances in order. A button appearance applies to `AuButton` specifically. Register `AuIconButton` separately. Use `TextStyle` when you want text element semantics as well as typography.

## Wrap or derive

Wrap an existing control when you want to standardize its content or defaults. Forward the interactions you support. For example, a link wrapper should pass `To` through to preserve its anchor.

```razor
<AuButton To="To" Clicked="Clicked" Disabled="Disabled" Modifier="Modifier"
          Class="primary-action" AdditionalAttributes="Attributes">
    @ChildContent
</AuButton>

@code {
    [Parameter] public NavTarget To { get; set; }
    [Parameter] public EventCallback<MouseEventArgs> Clicked { get; set; }
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public ModifiersBuilder? Modifier { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public IReadOnlyDictionary<string, object>? Attributes { get; set; }
}
```

For a new HTML structure, create `StatusTag.razor`. Use the component's own type as the generic argument and explicitly render the applied attributes.

```razor
@inherits AuControlBase<StatusTag>
@using Aurila.Design

<span @attributes="GetAppliedAttributes()">@ChildContent</span>

@code {
    [Parameter] public bool Active { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected override void BuildClass(ClassBuilder builder)
    {
        base.BuildClass(builder);
        builder.Add("status-tag").AddIf(Active, "status-tag--active");
    }

    protected override void BuildStyle(StyleBuilder builder)
    {
        base.BuildStyle(builder);
        builder.Add("font-weight", Active ? "600" : "400");
    }
}
```

The new tag accepts `Class`, `Style`, `Appearance`, `Modifier` and the other [base attributes](reference/bases.md#aucontrolbase). It does not acquire sizing or click semantics automatically. Choose [the appropriate base class](reference/bases.md) for those capabilities.
