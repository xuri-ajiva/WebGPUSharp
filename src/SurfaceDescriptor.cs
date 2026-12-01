using WebGpuSharp.FFI;

namespace WebGpuSharp;


///  <inheritdoc cref="SurfaceDescriptorFFI" />
public ref partial struct SurfaceDescriptor
{
    internal ref ChainedStruct _next;
    internal readonly WGPURefText _canvasSelector;
    internal readonly bool _hasCanvasSelector;

    ///  <inheritdoc cref="SurfaceDescriptorFFI.Label" />
    public WGPURefText Label;

    /// <summary>Describes a browser canvas using a CSS selector. The selector is read during surface creation.</summary>
    public SurfaceDescriptor(WGPURefText canvasSelector)
    {
        _canvasSelector = canvasSelector;
        _hasCanvasSelector = true;
    }

    /// <summary>Describes a browser canvas. The selector's UTF-8 data must remain valid during surface creation.</summary>
    public SurfaceDescriptor(ref EmscriptenSurfaceSourceCanvasHTMLSelectorFFI source)
    {
        source.Chain.SType = SType.EmscriptenSurfaceSourceCanvasHTMLSelector;
        _next = ref source.Chain;
    }

    public SurfaceDescriptor(ref SurfaceSourceXCBWindowFFI source)
    {
        source.Chain.SType = SType.SurfaceSourceXCBWindow;
        _next = ref source.Chain;
    }

    public SurfaceDescriptor(ref SurfaceSourceMetalLayerFFI source)
    {
        source.Chain.SType = SType.SurfaceSourceMetalLayer;
        _next = ref source.Chain;
    }

    public SurfaceDescriptor(ref SurfaceSourceXlibWindowFFI source)
    {
        source.Chain.SType = SType.SurfaceSourceXlibWindow;
        _next = ref source.Chain;
    }

    public SurfaceDescriptor(ref SurfaceSourceWindowsHWNDFFI source)
    {
        source.Chain.SType = SType.SurfaceSourceWindowsHWND;
        _next = ref source.Chain;
    }

    public SurfaceDescriptor(ref SurfaceSourceWaylandSurfaceFFI source)
    {
        source.Chain.SType = SType.SurfaceSourceWaylandSurface;
        _next = ref source.Chain;
    }

    public SurfaceDescriptor(ref SurfaceSourceAndroidNativeWindowFFI source)
    {
        source.Chain.SType = SType.SurfaceSourceAndroidNativeWindow;
        _next = ref source.Chain;
    }
}