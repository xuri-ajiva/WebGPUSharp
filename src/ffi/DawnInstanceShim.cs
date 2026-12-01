using System.Runtime.InteropServices;

namespace WebGpuSharp.FFI;

internal static unsafe class DawnInstanceShim
{
    [DllImport("ajiva_dawn_shim", EntryPoint = "ajivaDawnCreateInstance", CallingConvention = CallingConvention.Cdecl)]
    private static extern InstanceHandle CreateNativeInstance(InstanceDescriptorFFI* descriptor,
        DawnBackendValidationLevel backendValidation, LoggingCallbackInfoFFI loggingCallback);

    internal static InstanceHandle CreateInstance(InstanceDescriptorFFI* descriptor, DawnInstanceOptions options)
    {
        try
        {
            return CreateNativeInstance(descriptor, options.BackendValidation, options.LoggingCallback);
        }
        catch (DllNotFoundException exception)
        {
            throw new PlatformNotSupportedException("Dawn instance options require the ajiva_dawn_shim native library.", exception);
        }
        catch (EntryPointNotFoundException exception)
        {
            throw new PlatformNotSupportedException("The ajiva_dawn_shim native library does not support Dawn instance options.", exception);
        }
    }
}
