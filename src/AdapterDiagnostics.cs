using System.Runtime.InteropServices;

namespace WebGpuSharp;

/// <summary>Optional Dawn adapter properties. An unavailable property has no value.</summary>
/// <param name="MemoryHeaps">Memory heaps reported by the backend, in native order.</param>
/// <param name="D3DShaderModel">The D3D shader model as major times 10 plus minor.</param>
/// <param name="VulkanDriverVersion">The Vulkan driver's raw implementation-defined version.</param>
public readonly record struct AdapterDiagnostics(
    IReadOnlyList<MemoryHeapInfo>? MemoryHeaps,
    uint? D3DShaderModel,
    uint? VulkanDriverVersion);

/// <summary>Memory placement and CPU access properties reported by Dawn.</summary>
[Flags]
public enum MemoryHeapProperties : ulong
{
    None = 0,
    DeviceLocal = 1,
    HostVisible = 2,
    HostCoherent = 4,
    HostUncached = 8,
    HostCached = 16,
}

/// <summary>Properties and size in bytes of one adapter memory heap.</summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct MemoryHeapInfo
{
    public readonly MemoryHeapProperties Properties;
    public readonly ulong Size;
}

/// <summary>Format-specific Dawn capabilities. DRM modifiers are available on some Vulkan platforms.</summary>
public readonly record struct AdapterFormatCapabilities(IReadOnlyList<DrmFormatModifier>? DrmModifiers);

/// <summary>A DRM format modifier and the number of memory planes it uses.</summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct DrmFormatModifier
{
    public readonly ulong Modifier;
    public readonly uint PlaneCount;
}
