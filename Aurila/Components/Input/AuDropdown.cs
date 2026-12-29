using Aurila.Contracts.Input;
using Aurila.Contracts.Layout;
using Aurila.Design;
using Microsoft.JSInterop;
using Ocluse.LiquidSnow.Utils;

namespace Aurila.Components.Input;

public class AuDropdown<TValue> : AuFieldBase<AuDropdown<TValue>, TValue>, ICollectionView<TValue>, IAuxiliaryContentFieldComponent, IHasMargin, IAsyncDisposable
{
    private readonly string _anchorName = "--" + IdGenerator.GenerateId(IdKind.Standard, 6).ToLowerInvariant();

    private ElementReference _popoverElement;
    private ElementReference _inputElement;
    private DotNetObjectReference<AuDropdown<TValue>>? _self;
    private IJSObjectReference? _observer;
    private bool _isOpen;

    protected override ElementReference? FocusElement => _inputElement;

    [Parameter]
    public IEnumerable<TValue>? Items { get; set; }

    [Parameter]
    public RenderFragment<TValue>? ItemTemplate { get; set; }

    [Parameter]
    public RenderFragment<(TValue Value, bool? Selected)>? AdvancedItemTemplate { get; set; }

    [Parameter]
    public bool? ClearOnSimilar { get; set; }

    [Parameter]
    public string? OpenClass { get; set; }

    [Parameter]
    public string? ClosedClass { get; set; }

    [Parameter]
    public string? ItemClass { get; set; }

    [Parameter]
    public string? PopoverClass { get; set; }

    [Parameter]
    public RenderFragment? PlaceholderContent { get; set; }

    [Parameter]
    public Func<TValue?, string>? ToStringFunc { get; set; }

    [Parameter]
    public CssLength? Margin { get; set; }

    [Parameter]
    public CssLength? MarginHorizontal { get; set; }

    [Parameter]
    public CssLength? MarginVertical { get; set; }

    [Parameter]
    public CssLength? MarginRight { get; set; }

    [Parameter]
    public CssLength? MarginLeft { get; set; }

    [Parameter]
    public CssLength? MarginTop { get; set; }

    [Parameter]
    public CssLength? MarginBottom { get; set; }

    [Inject]
    private AurilaJSInterop JSInterop { get; set; } = default!;

    protected override void BuildClass(ClassBuilder classBuilder)
    {
        base.BuildClass(classBuilder);
        classBuilder.Add("au-dropdown").AddIfElse(_isOpen, OpenClass, ClosedClass);
    }

    protected override void BuildInput(RenderTreeBuilder builder)
    {
        builder.OpenElement(1, "div");
        {
            builder.AddAttribute(2, "class", "input");
            if (!Disabled && !ReadOnly)
            {
                builder.AddAttribute(3, "onclick", EventCallback.Factory.Create(this, HandleDropdownClick));
            }
            if (Value != null)
            {
                if (AdvancedItemTemplate != null)
                {
                    builder.AddContent(4, AdvancedItemTemplate((Value, null)));
                }
                else if (ItemTemplate != null)
                {
                    builder.AddContent(5, ItemTemplate(Value));
                }
                else
                {
                    builder.OpenElement(6, "span");
                    {
                        builder.AddContent(7, Value.GetDisplayValue(ToStringFunc));
                    }
                    builder.CloseElement();
                }
            }
            else
            {
                if (PlaceholderContent != null)
                {
                    builder.AddContent(8, PlaceholderContent);
                }
                else if (Placeholder.IsNotEmpty())
                {
                    builder.OpenElement(9, "span");
                    {
                        builder.AddAttribute(10, "class", "placeholder");
                        builder.AddContent(11, Placeholder);
                    }
                    builder.CloseElement();
                }
            }
            builder.AddElementReferenceCapture(12, reference => _inputElement = reference);
        }
        builder.CloseElement();
    }

    public void BuildAuxiliaryContent(RenderTreeBuilder builder)
    {
        builder.OpenElement(1, "div");
        {
            builder.AddAttribute(2, "class", new ClassBuilder().Add("au-dropdown__popup").Add(PopoverClass).ToString());
            builder.AddAttribute(3, "style", $"position-anchor: {_anchorName};");
            builder.AddAttribute(4, "popover");
            builder.AddElementReferenceCapture(5, (value) => _popoverElement = value);
            if (Items != null && Items.Any())
            {
                foreach (TValue item in Items)
                {
                    builder.OpenElement(6, "div");
                    {
                        builder.SetKey(item);

                        bool selected = EqualityComparer<TValue>.Default.Equals(item, Value);
                        string itemClass = new ClassBuilder()
                            .Add("au-dropdown__item")
                            .AddIf(selected, "selected")
                            .Add(ItemClass)
                            .ToString();

                        builder.AddAttribute(7, "class", itemClass);
                        if (!Disabled && !ReadOnly)
                        {
                            builder.AddAttribute(8, "onclick", EventCallback.Factory.Create(this, () => HandleItemClickAsync(item)));
                        }

                        if (AdvancedItemTemplate != null)
                        {
                            builder.AddContent(9, AdvancedItemTemplate, (item, selected));
                        }
                        else if (ItemTemplate != null)
                        {
                            builder.AddContent(10, ItemTemplate, item);
                        }
                        else
                        {
                            builder.OpenElement(12, "span");
                            {
                                builder.AddContent(13, item.GetDisplayValue(ToStringFunc));
                            }
                            builder.CloseElement();
                        }
                    }
                    builder.CloseElement();
                }
            }
            builder.CloseElement();
        }
    }

    protected override void BuildAttributes(IDictionary<string, object> attributes)
    {
        base.BuildAttributes(attributes);
        attributes.Add("data-anchor-name", _anchorName);
    }

    protected override void BuildStyle(StyleBuilder styleBuilder)
    {
        base.BuildStyle(styleBuilder);
        styleBuilder.Add("anchor-name", _anchorName);
    }

    private async Task HandleDropdownClick()
    {
        if (_observer is null)
        {
            _self ??= DotNetObjectReference.Create(this);
            _observer = await JSInterop.CreateObjectAsync("PopoverObserver", _popoverElement, _self);
        }

        await JSInterop.ShowPopoverAsync(_popoverElement);
    }

    [JSInvokable]
    public Task OnPopoverToggled(bool open)
    {
        _isOpen = open;
        return InvokeAsync(StateHasChanged);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (_isOpen && (Disabled || ReadOnly))
        {
            await JSInterop.HidePopoverAsync(_popoverElement);
        }
    }

    private async Task HandleItemClickAsync(TValue item)
    {
        if (EqualityComparer<TValue>.Default.Equals(item, Value) && (ClearOnSimilar == true))
        {
            await NotifyValueChange(default);
        }
        else
        {
            await NotifyValueChange(item);
        }

        await JSInterop.HidePopoverAsync(_popoverElement);
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_observer is not null)
            {
                await _observer.InvokeVoidAsync("dispose");
                await _observer.DisposeAsync();
            }
        }
        catch (JSDisconnectedException) { }
        finally
        {
            _self?.Dispose();
            Dispose();
        }
    }
}
