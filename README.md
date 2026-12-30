# Aurila

Aurila is a mobile-first Blazor component library for .NET 10. It gives you controls, layouts, forms and navigation that you can style with Material, Fluent or your own appearance provider.

## Documentation

[Read the guides](docs/README.md) or [browse the component reference](docs/reference/README.md) for Razor examples, inherited parameters, rendered markup and state classes.

| I want to… | Guide |
| --- | --- |
| Build my first screen | [Getting started](docs/getting-started.md) |
| Set widths, arrange controls and handle clicks | [Layout and buttons](docs/layout-and-buttons.md) |
| Style component states or create a control | [Styling and extension](docs/styling.md) |
| Validate input and submit a form | [Forms and text input](docs/forms.md) |
| Scroll, load more rows or refresh a list | [Collections](docs/collections.md) |
| Confirm a choice and display feedback | [Dialogs and feedback](docs/feedback.md) |
| Link to pages and share filters | [Navigation](docs/navigation.md) |
| Keep pages mounted and restore state | [State and layouts](docs/navigation-state.md) |
| Protect unsaved changes | [Navigation guards](docs/navigation-guards.md) |
| Open a new tab and handle browser links | [Aurila.Web](docs/web.md) |

These guides follow the source in this checkout. Aurila is in preview, so APIs may differ between releases.

## Why Aurila?

Imagine scrolling through a feed, opening a post and pressing Back. You expect to return to the same item without waiting for the feed to load again. Aurila can keep selected pages mounted while you navigate, and it lets you decide which state to restore when a page is rebuilt.

Mobile interactions also shape the components. A scrolling list can request more items at either end. A bottom sheet can respond to a close request. A message field can handle the virtual keyboard's Enter key separately from a physical keyboard shortcut.

## Projects

| Project | Role |
| --- | --- |
| [Aurila](Aurila) | Components, functional CSS, JavaScript interop, appearance contracts and browser navigation |
| [Aurila.Web](Aurila.Web) | Browser implementation of `ILinkOpener` |
| [Aurila.Material](Aurila.Material) | Material theme, variants, colour roles and typography |
| [Aurila.Fluent](Aurila.Fluent) | Fluent theme, variants, brand colours and typography |

Compare the [Material gallery](Aurila.Material.Gallery/Components/Gallery.razor) and [Fluent gallery](Aurila.Fluent.Gallery/Components/Gallery.razor) to see how the same controls look under each theme.
