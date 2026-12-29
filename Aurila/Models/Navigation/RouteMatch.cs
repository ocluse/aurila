namespace Aurila.Models.Navigation;

public record RouteMatch(Type PageType, object? Argument)
{
    /// <summary>The values captured by the specific template that matched this URL.</summary>
    public RouteParameters? Parameters { get; init; }
}
