[Reference](README.md) / Input · [Source](../../Aurila/Components/Input/AuForm.cs)

# AuForm

Coordinate validation and async submission for a group of controls.

`Aurila.Components.Input.AuForm`

```razor
<AuForm Context="form" Submitted="@(() => _saved = _note)">
    <AuTextBox @bind-Value="_note" Disabled="form.Disabled" />
    <AuButton Clicked="@(() => form.Submit())" Disabled="form.Disabled">Save</AuButton>
</AuForm>
<AuText>@_saved</AuText>

@code { private string? _note, _saved; }
```

## Rendering and behavior

Cascades `IForm` and passes a `FormContext` to child content without an HTML form wrapper. `GetContext()` returns the current context and `StartAsync()` runs the start workflow. See [validation and submission](../forms.md) for binding results, disabled states and exception handling.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment<FormContext>` | — | **Editor required.** Template receiving the form context. |
| `OnStart` | `Func<Task>?` | — | Asynchronous form initialization. |
| `Submitted` | `EventCallback` | — | Invoked once all validators pass. |
| `SubmissionError` | `Func<Exception, bool>?` | — | Return true to consume a submission exception. |
