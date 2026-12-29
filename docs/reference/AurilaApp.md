[Reference](README.md) / App and scope · [Source](../../Aurila/Components/AurilaApp.cs)

# AurilaApp

Initialize one browser ledger before rendering the app shell.

`Aurila.Components.AurilaApp`

```razor
<AurilaApp>
    <AuText>Ready</AuText>
</AurilaApp>
```

## Rendering and behavior

No DOM wrapper. Initialization awaits JavaScript, then cascades the app instance and opens [AuAppearanceScope](AuAppearanceScope.md). A component reference exposes `Snapshot`. Disposal releases the ledger. Keep this root mounted when swapping layouts. See [browser setup](../web.md).

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | — | Content rendered inside the component. |
