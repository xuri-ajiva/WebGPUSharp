using System.Buffers;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using WebGpuSharp.Internal;
using WebGpuSharp.Marshalling;
using static WebGpuSharp.Marshalling.WebGPUMarshal;

namespace WebGpuSharp.FFI;

public unsafe readonly partial struct AdapterHandle :
    IDisposable, IWebGpuHandleNeedInstance<AdapterHandle, Adapter>
{
    /// <returns>The features supported.</returns>
    /// <inheritdoc cref="GetFeatures(SupportedFeaturesFFI*)" />
    public readonly FeatureName[] GetFeatures()
    {
        bool gotFeatures = false;
        SupportedFeaturesFFI supportedFeaturesFFI;
        Unsafe.SkipInit(out supportedFeaturesFFI);
        try
        {
            WebGPU_FFI.AdapterGetFeatures(this, &supportedFeaturesFFI);
            gotFeatures = true;
            FeatureName[] features = new FeatureName[supportedFeaturesFFI.FeatureCount];
            var supportedFeaturesFFISpan = new Span<FeatureName>(supportedFeaturesFFI.Features, (int)supportedFeaturesFFI.FeatureCount);
            supportedFeaturesFFISpan.CopyTo(features);
            return features;
        }
        finally
        {
            if (gotFeatures)
            {
                WebGPU_FFI.SupportedFeaturesFreeMembers(supportedFeaturesFFI);
            }
        }
    }

    /// <returns>If true the call was successful, false otherwise.</returns>
    /// <inheritdoc cref="GetLimits(Limits*)"/>
    public readonly bool GetLimits(out Limits limits)
    {
        limits = default;
        fixed (Limits* limitsPtr = &limits)
        {
            return WebGPU_FFI.AdapterGetLimits(this, limitsPtr) == Status.Success;
        }
    }

    /// <returns>If true the call was successful, false otherwise.</returns>
    /// <inheritdoc cref="GetLimits(Limits*)"/>
    public readonly bool GetLimits(out Limits limits, out CompatibilityModeLimits compatibilityModeLimits)
    {
        unsafe
        {
            limits = default;
            compatibilityModeLimits = new CompatibilityModeLimits()
            {
                Chain = new ChainedStruct()
                {
                    SType = SType.CompatibilityModeLimits,
                    Next = null
                }
            };
            fixed (CompatibilityModeLimits* compatibilityModeLimitsPtr = &compatibilityModeLimits)
            {
                compatibilityModeLimits.Chain.Next = &compatibilityModeLimitsPtr->Chain;
                fixed (Limits* limitsPtr = &limits)
                {
                    bool result = WebGPU_FFI.AdapterGetLimits(this, limitsPtr) == Status.Success;
                    limits.NextInChain = null;
                    return result;
                }

            }
        }
    }


    /// <returns>The limits or null if it failed</returns>
    /// <inheritdoc cref="GetLimits(Limits*)"/>
    public readonly Limits? GetLimits()
    {
        Limits limits = default;
        if (WebGPU_FFI.AdapterGetLimits(this, &limits) == Status.Success)
        {
            return limits;
        }
        else
        {
            return null;
        }
    }

    /// <returns>The AdapterInfo or null if it failed</returns>
    /// <inheritdoc cref="GetInfo(AdapterInfoFFI*)"/>
    public readonly AdapterInfo? GetInfo()
    {
        AdapterInfoFFI adapterInfoFFI = default;
        WebGPU_FFI.AdapterGetInfo(this, &adapterInfoFFI);
        var outAdapterInfo = new AdapterInfo(adapterInfoFFI);
        WebGPU_FFI.AdapterInfoFreeMembers(adapterInfoFFI);
        return outAdapterInfo;
    }

    // Dawn extension feature IDs from webgpu.h.
    private const FeatureName MemoryHeapsFeature = (FeatureName)0x00050014;
    private const FeatureName D3DPropertiesFeature = (FeatureName)0x00050015;
    private const FeatureName VkPropertiesFeature = (FeatureName)0x00050016;
    private const FeatureName FormatCapabilitiesFeature = (FeatureName)0x00050017;
    private const FeatureName DrmFormatCapabilitiesFeature = (FeatureName)0x00050018;

    /// <summary>Queries the adapter properties supported by native Dawn and copies its memory heap data.</summary>
    public AdapterDiagnostics GetDiagnostics()
    {
        if (OperatingSystem.IsBrowser())
        {
            return default;
        }

        AdapterInfoFFI info = default;
        AdapterPropertiesMemoryHeapsFFI heaps = default;
        AdapterPropertiesD3DFFI d3d = default;
        AdapterPropertiesVkFFI vulkan = default;

        if (HasFeature(MemoryHeapsFeature))
        {
            heaps.Chain = new ChainedStruct { SType = SType.AdapterPropertiesMemoryHeaps, Next = info.NextInChain };
            info.NextInChain = &heaps.Chain;
        }
        if (HasFeature(D3DPropertiesFeature))
        {
            d3d.Chain = new ChainedStruct { SType = SType.AdapterPropertiesD3D, Next = info.NextInChain };
            info.NextInChain = &d3d.Chain;
        }
        if (HasFeature(VkPropertiesFeature))
        {
            vulkan.Chain = new ChainedStruct { SType = SType.AdapterPropertiesVk, Next = info.NextInChain };
            info.NextInChain = &vulkan.Chain;
        }

        if (info.NextInChain == null)
        {
            return default;
        }

        try
        {
            if (WebGPU_FFI.AdapterGetInfo(this, &info) != Status.Success)
            {
                return default;
            }

            return new AdapterDiagnostics(
                heaps.Chain.SType == SType.AdapterPropertiesMemoryHeaps
                    ? new ReadOnlySpan<MemoryHeapInfo>(heaps.HeapInfo, checked((int)heaps.HeapCount)).ToArray()
                    : null,
                d3d.Chain.SType == SType.AdapterPropertiesD3D ? d3d.ShaderModel : null,
                vulkan.Chain.SType == SType.AdapterPropertiesVk ? vulkan.DriverVersion : null);
        }
        finally
        {
            if (heaps.HeapInfo != null)
            {
                WebGPU_FFI.AdapterPropertiesMemoryHeapsFreeMembers(heaps);
            }
            WebGPU_FFI.AdapterInfoFreeMembers(info);
        }
    }

    /// <summary>Queries optional Dawn capabilities for a format, or returns null when the query is unavailable.</summary>
    public AdapterFormatCapabilities? GetFormatCapabilities(TextureFormat format)
    {
        if (OperatingSystem.IsBrowser() || !HasFeature(FormatCapabilitiesFeature))
        {
            return null;
        }

        var drm = new DawnDrmFormatCapabilitiesFFI { Chain = new ChainedStruct { SType = SType.DawnDrmFormatCapabilities } };
        bool hasDrm = HasFeature(DrmFormatCapabilitiesFeature);
        var capabilities = new DawnFormatCapabilitiesFFI { NextInChain = hasDrm ? &drm.Chain : null };
        try
        {
            if (WebGPU_FFI.AdapterGetFormatCapabilities(this, format, &capabilities) != Status.Success)
            {
                return null;
            }

            return new AdapterFormatCapabilities(hasDrm
                ? new ReadOnlySpan<DrmFormatModifier>(drm.Properties, checked((int)drm.PropertiesCount)).ToArray()
                : null);
        }
        finally
        {
            if (drm.Properties != null)
            {
                WebGPU_FFI.DawnDrmFormatCapabilitiesFreeMembers(drm);
            }
        }
    }

    public void Dispose()
    {
        if (_ptr != UIntPtr.Zero)
        {
            WebGPU_FFI.AdapterRelease(this);
        }
    }

    public static ref nuint AsPointer(ref AdapterHandle handle)
    {
        return ref Unsafe.AsRef(in handle._ptr);
    }

    public static AdapterHandle GetNullHandle()
    {
        return Null;
    }

    public static bool IsNull(AdapterHandle handle)
    {
        return handle == Null;
    }

    public static AdapterHandle UnsafeFromPointer(nuint pointer)
    {
        return new AdapterHandle(pointer);
    }

    public Adapter? ToSafeHandle(Instance instance)
    {
        return ToSafeHandle<Adapter, AdapterHandle>(this, instance);
    }

    public static void Reference(AdapterHandle handle)
    {
        WebGPU_FFI.AdapterAddRef(handle);
    }

    public static void Release(AdapterHandle handle)
    {
        WebGPU_FFI.AdapterRelease(handle);
    }
}