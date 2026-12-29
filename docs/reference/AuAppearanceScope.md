[Reference](README.md) / App and scope · [Source](../../Aurila/Components/AuAppearanceScope.cs)

# AuAppearanceScope

Give a subtree its own appearance provider.

`Aurila.Components.AuAppearanceScope`

```razor
<AuAppearanceScope IsFixed="false">
    <AuButton>Preview</AuButton>
</AuAppearanceScope>
```

## Rendering and behavior

Cascades a provider without a visible wrapper. Supply `Provider` to pick one explicitly. A missing provider still allows the controls to render with their functional styles. See [styling](../styling.md) for a working provider.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Provider` | `IAppearanceProvider?` | — | Appearance source for descendants. Falls back to the registered provider. |
| `IsFixed` | `bool` | `true` | Keep true for a stable provider. Set false when replacing it at runtime. |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
