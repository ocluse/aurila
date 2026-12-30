[Documentation](README.md) / Layout and actions

# Size, arrange and activate controls

Use these examples in the [starter app](getting-started.md). Start with a toolbar. The row owns the spacing, the spacer takes any spare width and the button controls its own dimensions.

```razor
<AuRow Padding="16" PaddingVertical="8" Gap="12" VerticalAlignment="Alignment.Center">
    <AuText>Basket (@_count)</AuText>
    <AuSpacer Weight="1" />
    <AuButton Width="128" MinHeight="44" Clicked="@(() => _count++)">Add item</AuButton>
</AuRow>

@code { private int _count; }
```

## Lengths in Razor

For a parameter of type `CssLength` or `CssLength?`, **a number means pixels**. Razor treats a numeric component attribute as a C# expression. An integer can convert through `double` into `CssLength`. You can therefore use `Width="240"`, `Height="44.5"`, `Gap="8"` or `Padding="16"` directly.

```razor
<AuColumn Gap="Space">
    <AuButton Width="240" Height="44.5" MaxWidth="@(100.Pc())">Fixed with a cap</AuButton>
    <AuButton Width="@(50.Pc())" MinWidth="@(10.Rem())">Half width</AuButton>
    <AuButton Width="@Flexible">Calculated</AuButton>
    <AuButton Width="CssLength.FitContent">Fit content</AuButton>
</AuColumn>

@code {
    private const int Space = 12;
    private static readonly CssLength Flexible = "calc(100% - 2rem)";
}
```

| Expression | CSS | Typical use |
| --- | --- | --- |
| `240` or `240.Px()` | `240px` | Dimensions and spacing |
| `50.Pc()` | `50%` | Fraction of a containing dimension |
| `1.5.Em()`, `1.Rem()` | `1.5em`, `1rem` | Element or root font-relative sizing |
| `20.Vw()`, `50.Vh()` | `20vw`, `50vh` | Viewport width and height |
| `10.Vmin()`, `10.Vmax()` | `10vmin`, `10vmax` | Smaller or larger viewport dimension |
| `100.Dvh()`, `100.Dvw()` | `100dvh`, `100dvw` | Dynamic viewport units |
| `1.Fr()` | `1fr` | Grid tracks, where fractions are valid |

All helpers extend both `int` and `double` in the `Aurila` namespace. `CssLength.Auto`, `FitContent`, `MinContent` and `MaxContent` cover common keywords. You can also construct `new CssLength(75, CssUnit.Percent)`. Numeric instances expose `Value` and `Unit`. An implicit string stores `Raw` and passes through unchanged.

**Keep strings and numbers distinct.** For raw CSS use a C# string expression like `Width="@("clamp(10rem, 50%, 30rem)")"`. The string `"240"` stays unitless. In a plain HTML `style` attribute write valid CSS including the unit. A string parameter such as `ColumnDefinitions` already accepts literal CSS directly.

Check the [component reference](reference/README.md) first. Buttons, icon buttons and images expose all six size bounds. Rows and columns take spacing but have no `Width` parameter. Use `Style="width: 20rem"` or a fill modifier. [AuSpacer](reference/AuSpacer.md) takes positive numbers in pixels. [AuHorizontalDivider](reference/AuHorizontalDivider.md) uses `Width` for thickness.

## Spacing and alignment

`Margin` is outside a component, `Padding` inside it and `Gap` between its children. The shared spacing pipeline applies all sides, then horizontal and vertical pairs, then individual edges. `Padding="16" PaddingHorizontal="12" PaddingLeft="4"` gives 16px top and bottom, 12px right and 4px left. The same rules apply to margin. Only controls exposing the corresponding parameters participate.

| Parent | Distribute available space | Align children | Distribute wrapped lines |
| --- | --- | --- | --- |
| [AuRow](reference/AuRow.md) | `HorizontalArrangement` | `VerticalAlignment` | `WrapVerticalArrangement` |
| [AuColumn](reference/AuColumn.md) | `VerticalArrangement` | `HorizontalAlignment` | `WrapHorizontalArrangement` |
| [AuGrid](reference/AuGrid.md) | Both arrangements position the tracks | Both alignments position items in cells | Define rows and columns |
| [AuBox](reference/AuBox.md) | Children share one cell | `ContentAlignment` | Use a flex layout to wrap |

Use `Arrangement.Start` or `End` horizontally and `Top` or `Bottom` vertically. Both axes accept `Center`, `SpaceBetween`, `SpaceAround` and `SpaceEvenly`. `Arrangement.EqualWeight` adds `au-arrangement-equal-weight`, whose direct children get `flex: 1`. `Wrap="true"` allows another line. Give a wrapping column a height constraint.

Use `Alignment.Center` or `Stretch` for either flex cross-axis and the direction-specific alternatives on the corresponding axis. Apply `Align` through a modifier to override placement of one child. It uses the **cascading layout parent**. A plain HTML wrapper can change the CSS layout without changing that cascade.

## Box placement

```razor
<AuBox ContentAlignment="Alignment.Center" Style="width: 80px; height: 80px">
    <AuSurface Shape="Shape.Circle" Background="#dbeafe" Padding="20">AB</AuSurface>
    <AuText Modifier="@(ModifierExtensions.Modify().Align(Alignment.BottomEnd).Offset(0, 4))">
        Online
    </AuText>
</AuBox>
```

The core stylesheet stacks direct children. `Center` emits `au-box-align-center` and `au-box-align-center-center` on the box. Corner choices include `TopStart`, `TopCenter`, `TopEnd`, `BottomStart`, `BottomCenter` and `BottomEnd`. Child alignment emits classes such as `au-box-item-bottom-end`. `Offset` translates the painted element and leaves its layout allocation intact.

## A responsive grid

```razor
<AuGrid Gap="12" ColumnGap="24" Breakpoints="_breakpoints">
    <AuGridItem FullWidth="true">Account</AuGridItem>
    <AuText>Name</AuText>
    <AuText>Sam</AuText>
</AuGrid>

@code {
    private readonly GridBreakpoint[] _breakpoints = [
        new(600, 999, GridDefinition.Cols("1fr", "2fr")),
        new(1000, null, GridDefinition.Grid("16rem minmax(0, 1fr)", "auto"))
    ];
}
```

Base tracks default to one column and automatic rows. At 600px the two text cells share a row. At 1000px the label gets a fixed track. These are viewport media queries. [AuGridItem](reference/AuGridItem.md) can span all columns, take raw grid line syntax or use numeric start and span. For repeated rows sharing track widths, see [subgrid and paging](collections.md).

## Give a screen a fixed header

[AuScaffold](reference/AuScaffold.md) supplies slots and wrapper classes. Add a class such as `Class="screen"` to its root. In a core-only app the following global CSS positions those slots. Place [AuScrollBox](reference/AuScrollBox.md) inside `ChildContent` so the header stays outside the scroll viewport.

```css
.screen.au-scaffold {
    height: 100dvh;
    display: grid;
    grid-template-rows: auto minmax(0, 1fr) auto;
    position: relative;
}
.screen > .au-scaffold__topbar { grid-row: 1; }
.screen > .au-scaffold__content { grid-row: 2; min-height: 0; }
.screen > .au-scaffold__bottombar { grid-row: 3; }
.screen > .au-scaffold__fab { position: absolute; right: 1rem; bottom: 4rem; }
.screen > .au-scaffold__snackbarhost { position: absolute; left: 1rem; bottom: 4rem; }
```

## Actions, links and keyboard behavior

| Configuration | Native clickable such as [AuButton](reference/AuButton.md) | Container such as [AuCard](reference/AuCard.md) |
| --- | --- | --- |
| No action | Button with `au-clickable` | Passive div |
| `Clicked` only | Button | Div, button role and tab stop |
| Resolved, enabled `To` | Anchor with `href` | Anchor with `href` |
| Unresolved destination | Button | Div with link role |
| Disabled interactive control | Disabled button | Div with `aria-disabled="true"` outside tab order |

Interactive containers add `au-interactive-container`. Both families use `au-clickable`, `au-clickable--link` for rendered links and `au-clickable--disabled` when disabled. Enabled interactive divs use JS for Enter and, for button roles, Space. After rendering, call `FocusAsync()` or `BlurAsync()` through a component reference.

- `Clicked` can be synchronous or asynchronous, with or without `MouseEventArgs`. `StopPropagation` limits Blazor event bubbling. It does not make nested links valid HTML.
- On a normal internal click the component awaits `Clicked`, evaluates `GetState` or uses `State`, then calls navigate or replace. Returning from `Clicked` does not cancel a supplied destination. For conditional navigation, omit `To` and call `Nav.Navigate` only after success.
- Use `To` under a [navigation host](navigation.md) to provide a real destination. See [browser behavior](web.md) for modified clicks, downloads and `Target`.
- `Submit="true"` sets native button type. Combining it with a destination throws. For [AuForm](forms.md) use its context callback.

See [styling and modifiers](styling.md), [CssLength](../Aurila/Models/CssLength.cs) and [shared styling](../Aurila/Design/StylingUtility.cs).
