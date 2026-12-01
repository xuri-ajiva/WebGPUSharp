namespace WebGpuSharp;

/// <inheritdoc cref="FFI.DeviceDescriptorFFI"/>
public ref partial struct DeviceDescriptor
{
    public DeviceDescriptor() { }

    /// <inheritdoc cref="FFI.DeviceDescriptorFFI.Label"/>
    public WGPURefText Label;
    /// <inheritdoc cref="FFI.DeviceDescriptorFFI.RequiredFeatures"/>
    public Span<FeatureName> RequiredFeatures;
    /// <inheritdoc cref="FFI.DeviceDescriptorFFI.RequiredLimits"/>
    public Limits? RequiredLimits;
    /// <inheritdoc cref="FFI.DeviceDescriptorFFI.DefaultQueue"/>
    public QueueDescriptor DefaultQueue;

    /// <summary>Dawn toggle names to enable. Ignored in browser builds.</summary>
    public ReadOnlySpan<string> EnabledToggles;

    /// <summary>Dawn toggle names to disable. Ignored in browser builds.</summary>
    public ReadOnlySpan<string> DisabledToggles;

    /// <inheritdoc cref="FFI.DeviceDescriptorFFI.DeviceLostCallbackInfo"/>
    public Action<DeviceLostReason, ReadOnlySpan<byte>>? DeviceLostCallback;
    /// <inheritdoc cref="FFI.DeviceDescriptorFFI.UncapturedErrorCallbackInfo"/>
    public Action<ErrorType, ReadOnlySpan<byte>>? UncapturedErrorCallback;
}