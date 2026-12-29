[Guides](../README.md) / Reference

# Component reference

Choose a component by task. Each page includes a Razor example, rendering behavior, state classes and parameters, including inherited ones. Use the [starter imports](../getting-started.md) for examples. Navigation examples assume [mapped destinations](../navigation.md). [Shared bases](bases.md) explains extension points.

**Editor required** marks parameters that Razor expects you to supply, even when the CLR type allows null. Defaults describe new instances before application styles and cascades. A dash means no supplied value or callback. For generic inputs, the bound type determines the default. Numeric [CSS lengths](../layout-and-buttons.md) use pixels.

## App and scope

| Component | Use it to… |
| --- | --- |
| [AurilaApp](AurilaApp.md) | Initialize one browser ledger before rendering the app shell. |
| [AuAppearanceScope](AuAppearanceScope.md) | Give a subtree its own appearance provider. |

## Controls

| Component | Use it to… |
| --- | --- |
| [AuButton](AuButton.md) | Run an action or link to a registered destination. |
| [AuIconButton](AuIconButton.md) | Give a compact, icon-only action an accessible name. |
| [AuFloatingActionButton](AuFloatingActionButton.md) | Put a prominent action in a scaffold slot. |
| [AuChip](AuChip.md) | Express a selectable action or current link. |
| [AuCircularProgress](AuCircularProgress.md) | Show ongoing work or a known completion fraction. |
| [AuHorizontalDivider](AuHorizontalDivider.md) | Separate sections with a horizontal rule. |
| [AuIcon](AuIcon.md) | Render the contents of a trusted SVG in a 24 × 24 viewBox. |
| [AuImage](AuImage.md) | Resolve image data and handle loading, missing and failed sources. |
| [AuSpacer](AuSpacer.md) | Reserve space or push siblings to opposite ends of a flex layout. |
| [AuText](AuText.md) | Render text with reusable typography and optional line clamping. |

## Input

| Component | Use it to… |
| --- | --- |
| [AuForm](AuForm.md) | Coordinate validation and async submission for a group of controls. |
| [AuCheckBox](AuCheckBox.md) | Bind a Boolean to a native checkbox and render a label from its state. |
| [AuSwitch](AuSwitch.md) | Toggle a Boolean from a clickable switch surface. |
| [AuTextBox](AuTextBox.md) | Edit a single string using a browser input type. |
| [AuNumberPicker](AuNumberPicker.md) | Edit a non-nullable numeric struct implementing `INumber<TValue>`. |
| [AuDatePicker](AuDatePicker.md) | Edit a calendar day without a time zone. |
| [AuDateTimePicker](AuDateTimePicker.md) | Edit local date and time in one field. |
| [AuTimePicker](AuTimePicker.md) | Edit a time of day independently of a date. |
| [AuTextField](AuTextField.md) | Compose multiline text with automatic sizing and separate Enter policies. |
| [AuDropdown](AuDropdown.md) | Select a single value using a native popover. |
| [AuChipSelect](AuChipSelect.md) | Choose visible options or turn each into a link. |
| [AuCalendar](AuCalendar.md) | Select a date while controlling the visible month, year and view separately. |

## Layout

| Component | Use it to… |
| --- | --- |
| [AuRow](AuRow.md) | Arrange children horizontally with optional wrapping. |
| [AuColumn](AuColumn.md) | Arrange children vertically and control their horizontal alignment. |
| [AuBox](AuBox.md) | Stack children in one area and position overlays. |
| [AuGrid](AuGrid.md) | Define CSS grid tracks and switch them at viewport widths. |
| [AuGridItem](AuGridItem.md) | Place content on particular lines or across several cells. |
| [AuSurface](AuSurface.md) | Apply a background, border, shape and spacing to one region. |
| [AuCard](AuCard.md) | Group a header, body and footer, optionally as one action. |
| [AuGroupBox](AuGroupBox.md) | Group related controls under a visual heading. |
| [AuAlertBox](AuAlertBox.md) | Place a short message alongside a graphic. |
| [AuTopAppBar](AuTopAppBar.md) | Compose the leading action, title and trailing actions in a header. |
| [AuScaffold](AuScaffold.md) | Keep persistent bars and overlays separate from the page body. |
| [AuScrollBox](AuScrollBox.md) | Create a scroll viewport and cascade its controller to descendants. |
| [AuLazyList](AuLazyList.md) | Render all loaded items and ask a pager for more at scroll boundaries. |
| [AuPullToRefreshBox](AuPullToRefreshBox.md) | Request a refresh from a pull gesture above scrollable content. |
| [AuHorizontalPager](AuHorizontalPager.md) | Swipe between a known number of indexed panels. |
| [AuHorizontalListPager](AuHorizontalListPager.md) | Swipe between items in an ordered collection. |
| [AuSnackbarHost](AuSnackbarHost.md) | Queue short, automatically dismissed status messages. |

## Modals

| Component | Use it to… |
| --- | --- |
| [AuDialog](AuDialog.md) | Ask for confirmation with parent-controlled visibility. |
| [AuBottomSheet](AuBottomSheet.md) | Present a draggable action surface at the bottom edge. |

## Navigation

See the [navigation API reference](navigation-api.md) for route generation, matching, navigator events, the browser ledger and a browser-free history test.

| Component | Use it to… |
| --- | --- |
| [AuNavHost](AuNavHost.md) | Render the current browser entry and provide an `INavigator` to descendants. |
| [AuAdaptiveNavigationLayout](AuAdaptiveNavigationLayout.md) | Place persistent navigation beside or below the current page. |
| [AuAdaptiveNavigation](AuAdaptiveNavigation.md) | Group route-aware destinations and choose a common matching policy. |
| [AuAdaptiveNavigationItem](AuAdaptiveNavigationItem.md) | Mark a destination active as the current route changes. |
| [AuBottomNavigation](AuBottomNavigation.md) | Group destinations in a bottom bar, with local or URL-driven selection. |
| [AuBottomNavigationItem](AuBottomNavigationItem.md) | Select a bottom destination explicitly or from the URL. |
