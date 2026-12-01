using WebGpuSharp.FFI;

namespace WebGpuSharp;

/// <summary>Backend validation requested when creating a native Dawn instance.</summary>
public enum DawnBackendValidationLevel
{
    Disabled,
    Partial,
    Full,
}

/// <summary>Instance options for consumers shipping the optional ajiva_dawn_shim library.</summary>
/// <param name="BackendValidation">Backend validation level applied before adapter selection.</param>
/// <param name="LoggingCallback">
/// Optional unmanaged instance logging callback. The caller must keep the callback and its userdata valid
/// until Dawn releases the instance and any retained native references.
/// </param>
public readonly record struct DawnInstanceOptions(
    DawnBackendValidationLevel BackendValidation = DawnBackendValidationLevel.Disabled,
    LoggingCallbackInfoFFI LoggingCallback = default);
