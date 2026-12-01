namespace WebGpuSharp.FFI;

/// <summary>Emscripten surface source for an HTML canvas.</summary>
public struct EmscriptenSurfaceSourceCanvasHTMLSelectorFFI
{
    /// <summary>Chain link with type <see cref="SType.EmscriptenSurfaceSourceCanvasHTMLSelector"/>.</summary>
    public ChainedStruct Chain;

    /// <summary>UTF-8 CSS selector for the canvas.</summary>
    public StringViewFFI Selector;
}
