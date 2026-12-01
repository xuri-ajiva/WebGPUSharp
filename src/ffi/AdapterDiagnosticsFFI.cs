using System.Runtime.InteropServices;

namespace WebGpuSharp.FFI;

internal unsafe struct AdapterPropertiesMemoryHeapsFFI
{
    public ChainedStruct Chain;
    public nuint HeapCount;
    public MemoryHeapInfo* HeapInfo;
}

internal struct AdapterPropertiesD3DFFI
{
    public ChainedStruct Chain;
    public uint ShaderModel;
}

internal struct AdapterPropertiesVkFFI
{
    public ChainedStruct Chain;
    public uint DriverVersion;
}

internal unsafe struct DawnFormatCapabilitiesFFI
{
    public ChainedStruct* NextInChain;
}

internal unsafe struct DawnDrmFormatCapabilitiesFFI
{
    public ChainedStruct Chain;
    public nuint PropertiesCount;
    public DrmFormatModifier* Properties;
}

public static unsafe partial class WebGPU_FFI
{
    [DllImport("webgpu_dawn", EntryPoint = "wgpuAdapterPropertiesMemoryHeapsFreeMembers", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void AdapterPropertiesMemoryHeapsFreeMembers(AdapterPropertiesMemoryHeapsFFI properties);

    [DllImport("webgpu_dawn", EntryPoint = "wgpuAdapterGetFormatCapabilities", CallingConvention = CallingConvention.Cdecl)]
    internal static extern Status AdapterGetFormatCapabilities(AdapterHandle adapter, TextureFormat format,
        DawnFormatCapabilitiesFFI* capabilities);

    [DllImport("webgpu_dawn", EntryPoint = "wgpuDawnDrmFormatCapabilitiesFreeMembers", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void DawnDrmFormatCapabilitiesFreeMembers(DawnDrmFormatCapabilitiesFFI capabilities);
}
