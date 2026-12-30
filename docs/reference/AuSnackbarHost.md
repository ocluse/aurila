[Reference](README.md) / Layout · [Source](../../Aurila/Components/Layout/AuSnackbarHost.cs)

# AuSnackbarHost

Queue short, automatically dismissed status messages.

`Aurila.Components.Layout.AuSnackbarHost`

```razor
<AuButton Clicked="Save">Save</AuButton>
<AuSnackbarHost @ref="_messages" MaxVisibleItems="2" />

@code {
    private AuSnackbarHost? _messages;
    private void Save() => _messages?.ShowMessage("Saved", TimeSpan.FromSeconds(2));
}
```

## Rendering and behavior

`div.au-snackbar-host` contains `div.au-snackbar` entries. `ShowMessage(message, duration)` returns immediately. `ShowMessageAsync(message, duration)` completes on dismissal. Duration defaults to four seconds. Keep the host mounted in a shared layout for messages that span page changes. See [feedback](../feedback.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `MaxVisibleItems` | `int` | `1` | Maximum simultaneous messages. Choose a positive value. |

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
| `Appearance` | `IAppearance<AuSnackbarHost>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
