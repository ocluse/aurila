using Aurila.Components.Controls;
using Aurila.Components.Input;
using Aurila.Components.Layout;
using Aurila.Design.Layout;
using Aurila.Design.Modifiers;
using Aurila.Enums.Input;
using Aurila.Models;
using Aurila.Models.Input;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;
using Ocluse.LiquidSnow.Validations;

namespace Aurila.Tests;

public class RenderingTests
{
    [Fact]
    public async Task HeightBoundsRespectUnitsAndStyleOverrides()
    {
        var html = await Render<AuButton>(new()
        {
            [nameof(AuButton.MinHeight)] = (CssLength)32,
            [nameof(AuButton.MaxHeight)] = 50.Vh(),
            [nameof(AuButton.Style)] = "min-height: 2rem"
        });
        Assert.Contains("min-height: 2rem;", html);
        Assert.Contains("max-height: 50vh;", html);
        Assert.DoesNotContain("min-height: 32px", html);

        var image = await Render<AuImage>(new() { [nameof(AuImage.MinHeight)] = (CssLength)32 });
        Assert.Contains("min-height: 32px;", image);
    }

    [Fact]
    public async Task CheckBoxCombinesInputAndSelectionStates()
    {
        var html = await Render<AuCheckBox>(new()
        {
            [nameof(AuCheckBox.Value)] = true,
            [nameof(AuCheckBox.Disabled)] = true,
            [nameof(AuCheckBox.Validation)] = ValidationResult.NotValid("Check this")
        });
        Assert.Contains("au-input--disabled", html);
        Assert.Contains("au-input__validation-invalid", html);
        Assert.Contains("au-checkbox--checked", html);
        Assert.DoesNotContain("au-checkbox--unchecked", html);
        Assert.Contains(" disabled", html);
    }

    [Fact]
    public async Task BoxAndChildUseBothAxesForCenterAlignment()
    {
        var html = await Render<AuBox>(new()
        {
            [nameof(AuBox.ContentAlignment)] = Alignment.Center,
            [nameof(AuBox.ChildContent)] = (RenderFragment)(b =>
            {
                b.OpenComponent<AuText>(0);
                b.AddAttribute(1, nameof(AuText.Modifier), ModifierExtensions.Modifier.Align(Alignment.Center));
                b.CloseComponent();
            })
        });
        Assert.Contains("au-box-align-center-center", html);
        Assert.Contains("au-box-item-center-center", html);
    }

    [Fact]
    public async Task DropdownKeepsBuiltInAndCustomClassesOnTheirOwnElements()
    {
        var html = await Render<AuDropdown<string>>(new()
        {
            [nameof(AuDropdown<string>.Items)] = new[] { "A", "B" },
            [nameof(AuDropdown<string>.Value)] = "A",
            [nameof(AuDropdown<string>.ItemClass)] = "option",
            [nameof(AuDropdown<string>.PopoverClass)] = "menu",
            [nameof(AuDropdown<string>.ClosedClass)] = "collapsed",
            [nameof(AuDropdown<string>.OpenClass)] = "expanded"
        });
        Assert.Contains("au-dropdown collapsed", html);
        Assert.DoesNotContain("expanded", html);
        Assert.Contains("au-dropdown__popup menu", html);
        Assert.Contains("au-dropdown__item selected option", html);
        Assert.Contains("au-dropdown__item option", html);
    }

    [Theory]
    [InlineData(CalendarViewMode.Days)]
    [InlineData(CalendarViewMode.Months)]
    [InlineData(CalendarViewMode.Years)]
    public async Task CalendarDisablesOnlyOutOfRangeButtons(CalendarViewMode view)
    {
        var date = new DateOnly(2026, 6, 15);
        var html = await Render<AuCalendar>(new()
        {
            [nameof(AuCalendar.State)] = new CalendarState
            {
                Month = date.Month, Year = date.Year, Today = date, Min = date, Max = date, ViewMode = view
            }
        });
        var buttons = html.Split("<button ").Skip(1).Select(s => s.Split('>')[0]).ToList();
        Assert.Single(buttons, b => !b.Contains(" disabled"));
        Assert.Contains(buttons, b => b.Contains(" disabled"));
        Assert.All(buttons, b => Assert.Equal(b.Contains("au-calendar__item--disabled"), b.Contains(" disabled")));
    }

    private static async Task<string> Render<T>(Dictionary<string, object?> parameters) where T : IComponent
    {
        await using var services = new ServiceCollection()
            .AddAurila()
            .AddSingleton<IJSRuntime, NoJavaScript>()
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<T>(ParameterView.FromDictionary(parameters));
            return component.ToHtmlString();
        });
    }

    private sealed class NoJavaScript : IJSRuntime
    {
        public ValueTask<T> InvokeAsync<T>(string identifier, object?[]? args)
            => throw new NotSupportedException(identifier);

        public ValueTask<T> InvokeAsync<T>(string identifier, CancellationToken token, object?[]? args)
            => throw new NotSupportedException(identifier);
    }
}
