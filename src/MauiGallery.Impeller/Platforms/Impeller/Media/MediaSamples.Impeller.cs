namespace MauiGallery.Features.Media;

/// <summary>
/// The Media samples' services on the Impeller backend: none. It has no web views (so no BlazorWebView) and no Map
/// handler.
/// </summary>
public static class MediaSamples
{
    public static MauiAppBuilder UseMediaSamples(this MauiAppBuilder builder) => builder;
}
