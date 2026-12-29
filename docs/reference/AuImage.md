[Reference](README.md) / Controls · [Source](../../Aurila/Components/Controls/AuImage.cs)

# AuImage

Resolve image data and handle loading, missing and failed sources.

`Aurila.Components.Controls.AuImage`

```razor
<AuImage Source="@(new UrlImageSource("/images/lake.jpg"))"
         Width="320" MaxWidth="@(100.Pc())" AspectRatio="16/9"
         Description="Lake at sunrise" ObjectFit="ObjectFit.Cover">
    <LoadingContent>Preparing image…</LoadingContent>
    <ErrorContent>Image unavailable</ErrorContent>
</AuImage>
```

## Rendering and behavior

The `div.au-image` carries dimensions. The main `img` receives `src` and, for a nonempty `Description`, `alt`. `ObjectFit` and `AspectRatio` style the nested image. To scale it to the wrapper, use a rule such as `.au-image > img { max-width: 100%; height: auto; }`. Supply `UrlImageSource`, `ByteArrayImageSource(data, format)` or `StreamImageSource(stream, format)`.

| Class | What appears |
| --- | --- |
| `au-image--loading` | Loader still resolving. Use `LoadingContent`, then placeholder. |
| `au-image--not-loading` | Resolved image or placeholder if no source. A browser download may still be in flight. |
| `au-image--error` | `ErrorContent`, then `ErrorSrc`, then placeholder. |

In each branch, `PlaceholderContent` wins over `PlaceholderSrc`. Use `Loaded` to track when the browser actually loads the main image.

The [default loader](../../Aurila/Services/DefaultImageLoader.cs) returns URLs as supplied. It encodes byte arrays and streams as base64 data URLs. A stream is copied from its current position. Providing `Source` again restarts resolution and requests cancellation of the previous load. A custom `IImageLoader.LoadAsync` should honor its cancellation token. A loader exception switches to the error branch without a browser `Error` event.

## Parameters

| Parameter | Type | Default | Usage |
| --- | --- | --- | --- |
| `Source` | `ImageSource?` | — | URL, bytes or stream to resolve. |
| `PlaceholderSrc` | `string?` | — | Fallback image URL. |
| `PlaceholderContent` | `RenderFragment?` | — | Fallback fragment preferred over the placeholder URL. |
| `LoadingContent` | `RenderFragment?` | — | Content during asynchronous source resolution. |
| `ErrorSrc` | `string?` | — | Image URL used after a failure. |
| `ErrorContent` | `RenderFragment?` | — | Failure fragment, preferred over the error URL. |
| `Description` | `string?` | — | Nonempty text becomes the main image’s `alt` attribute. Empty text omits the attribute. |
| `ImageLoader` | `IImageLoader?` | — | Per-instance loader override. |
| `Loaded` | `EventCallback` | — | Browser load event for the main image. |
| `Error` | `EventCallback` | — | Browser error event for the main image. |
| `Margin`, `MarginHorizontal`, `MarginVertical`, `MarginRight`, `MarginLeft`, `MarginTop`, `MarginBottom` | `CssLength?` | — | Outside spacing. A side overrides its axis, which overrides the all-sides value. |
| `Width` | `CssLength?` | — | Requested width. |
| `Height` | `CssLength?` | — | Requested height. |
| `MinWidth` | `CssLength?` | — | Lower bound on width. |
| `MaxWidth` | `CssLength?` | — | Upper bound on width. |
| `MinHeight` | `CssLength?` | — | Lower bound on height. |
| `MaxHeight` | `CssLength?` | — | Upper bound on height. |
| `ObjectFit` | `ObjectFit?` | — | How the image fits its bounds. |
| `AspectRatio` | `string?` | — | CSS ratio such as `16/9`. |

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
| `Appearance` | `IAppearance<AuImage>?` | — | Explicit appearance for this control, taking priority over the scoped default. |
| `Modifier` | `ModifiersBuilder?` | — | Ordered class, style and attribute modifiers. |
