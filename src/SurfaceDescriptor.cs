using WebGpuSharp.FFI;

namespace WebGpuSharp;


///  <inheritdoc cref="SurfaceDescriptorFFI" />
public ref partial struct SurfaceDescriptor
{
    internal ref ChainedStruct _next;

    ///  <inheritdoc cref="SurfaceDescriptorFFI.Label" />
    public WGPURefText Label;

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