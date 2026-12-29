[Aurila](../README.md) / Documentation

# Aurila and Aurila.Web

Build an interactive Blazor app with core controls, layouts and navigation. These guides use .NET 10 and follow the source in this checkout. Each example uses the [starter imports](getting-started.md#import-the-namespaces) unless it supplies additional ones.

**[Start with a working screen](getting-started.md)** · **[Browse the component reference](reference/README.md)** · **[Build a routed catalog](navigation.md)**

## Guides

| Goal | Read |
| --- | --- |
| Set up services, CSS and the root component | [Getting started](getting-started.md) |
| Use numeric widths, percentages, spacing and alignment | [Layout and buttons](layout-and-buttons.md) |
| Style controls by state, create appearances or write a custom modifier | [Styling and extension](styling.md) |
| Validate forms, bind values and configure Enter on different keyboards | [Forms and input](forms.md) |
| Load a paged grid, refresh on pull or swipe between panels | [Scrolling and collections](collections.md) |
| Edit a draft in a dialog or display temporary feedback | [Dialogs and feedback](feedback.md) |
| Map typed routes, generate links, bind queries and control history | [Navigation](navigation.md) |
| Look up navigation services and test history operations | [Navigation API reference](reference/navigation-api.md) |
| Restore data, retain pages and build a responsive shell | [Navigation state and layouts](navigation-state.md) |
| Register a guard and handle a dirty editor | [Leave guards](navigation-guards.md) |
| Open a new tab or troubleshoot browser integration | [Aurila.Web and browser links](web.md) |

## Find an API

The [component reference](reference/README.md) covers 49 public components. Each entry includes an example, rendered behavior and a parameter table including inherited options. [Base classes](reference/bases.md) collect the extension hooks and shared declarations.

| Area | Common starting points |
| --- | --- |
| [App and scope](reference/README.md#app-and-scope) | [AurilaApp](reference/AurilaApp.md), [AuAppearanceScope](reference/AuAppearanceScope.md) |
| [Controls](reference/README.md#controls) | [AuButton](reference/AuButton.md), [AuText](reference/AuText.md), [AuImage](reference/AuImage.md), [AuChip](reference/AuChip.md) |
| [Input](reference/README.md#input) | [AuForm](reference/AuForm.md), [AuTextBox](reference/AuTextBox.md), [AuTextField](reference/AuTextField.md), [AuCalendar](reference/AuCalendar.md), [AuDropdown](reference/AuDropdown.md) |
| [Layout](reference/README.md#layout) | [AuScaffold](reference/AuScaffold.md), [AuGrid](reference/AuGrid.md), [AuBox](reference/AuBox.md), [AuLazyList](reference/AuLazyList.md) |
| [Modals](reference/README.md#modals) | [AuDialog](reference/AuDialog.md), [AuBottomSheet](reference/AuBottomSheet.md) |
| [Navigation](reference/README.md#navigation) | [AuNavHost](reference/AuNavHost.md), [AuPage](reference/bases.md#aupage), [AuAdaptiveNavigationLayout](reference/AuAdaptiveNavigationLayout.md) |

## Common surprises

- **How does `Width="240"` work?** [CssLength accepts numbers as pixels](layout-and-buttons.md#lengths-in-razor). Check the parameter type before using a CSS string.
- **Why does a selected chip change color only in some apps?** [Selection adds a class](styling.md#follow-a-state-change-into-the-dom). Appearance CSS determines what that class looks like.
- **Why does Back show two pages?** [Retained entries stay mounted](navigation-state.md#page-classes-and-transitions). Supply an inactive-page rule.
- **Why does my guard never run?** [Register it with the navigator](navigation-guards.md), then refresh when the armed condition changes.
- **Why doesn't a submit button validate?** [AuForm uses a context callback](forms.md#how-submission-works). Native button submission is a separate path.
