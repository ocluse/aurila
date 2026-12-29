using Aurila.Contracts.Navigation;
using Aurila.Models.Navigation;
using Aurila.Services.Navigation;
using Microsoft.Extensions.Options;

namespace Aurila.Tests;

public class PageStoreTests
{
    private sealed class ItemPage : IPage;
    private sealed class MissingPage : IPage;

    private static NavEntryRef Entry(string path) => new("key", "id", 0, null, path, null);

    [Fact]
    public void NamedRouteUsesItsOwnParametersOnFirstVisitAndReplacement()
    {
        var options = new AurilaRoutingOptions();
        options.MapRoute<ItemPage>("/items/{slug}");
        options.MapRoute<ItemPage>("/alias/{id:int}", "alias", p => p.GetRequired<int>("id"));
        var routes = Options.Create(options);
        var store = new PageStore(new RouteRegistry(routes));
        var generator = new RouteGenerator(routes);
        var url = generator.GetUrl(NavTarget.To<ItemPage>(new { id = 7, q = "two words" }, "alias"));

        var page = store.Resolve(Entry(url), null);
        Assert.Equal(7, page.RouteArgument);
        Assert.Equal("7", page.RouteParameters.Path["id"]);
        Assert.Equal("two words", page.RouteParameters.Query["q"]);

        Assert.Same(page, store.Resolve(Entry("/items/example"), null));
        Assert.Equal("example", page.RouteParameters.Path["slug"]);
        Assert.Null(page.RouteArgument);
        Assert.Same(page, store.Resolve(Entry("/alias/9?id=30"), null));
        Assert.Equal("9", page.RouteParameters.Path["id"]);
        Assert.Equal("30", page.RouteParameters.Query["id"]);
        Assert.Equal(9, page.RouteArgument);
    }

    [Fact]
    public void FallbackReceivesTheQueryAndRebindsItsArgument()
    {
        var options = new AurilaRoutingOptions();
        options.MapFallbackRoute<MissingPage>(p => p.GetRequired("reason"));
        var store = new PageStore(new RouteRegistry(Options.Create(options)));
        var entry = Entry("/missing?reason=not%20found#top");

        Assert.Equal(typeof(MissingPage), store.PeekPageType(entry.Path!, typeof(ItemPage)));
        var page = store.Resolve(entry, typeof(ItemPage));
        Assert.Equal("not found", page.RouteArgument);
        Assert.Equal("not found", page.RouteParameters.Query["reason"]);
        Assert.Same(page, store.Resolve(Entry("/missing?reason=gone"), typeof(ItemPage)));
        Assert.Equal("gone", page.RouteArgument);
    }

    [Fact]
    public void StartPageTakesPrecedenceOverFallbackOnlyForUnmappedRoot()
    {
        var options = new AurilaRoutingOptions();
        options.MapFallbackRoute<MissingPage>(_ => "fallback");
        var store = new PageStore(new RouteRegistry(Options.Create(options)));
        var root = store.Resolve(Entry("/?q=home"), typeof(ItemPage));
        Assert.Equal(typeof(ItemPage), root.PageType);
        Assert.Equal("home", root.RouteParameters.Query["q"]);
        Assert.Null(root.RouteArgument);
        var missing = store.Resolve(Entry("/missing"), typeof(ItemPage));
        Assert.Equal(typeof(MissingPage), missing.PageType);
        Assert.Equal("fallback", missing.RouteArgument);
    }
}
