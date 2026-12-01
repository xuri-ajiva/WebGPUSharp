using System.Runtime.InteropServices;

namespace WebGpuSharp.FFI;

/// <summary>The native callback and userdata for Dawn logging.</summary>
public unsafe struct LoggingCallbackInfoFFI
{
    public ChainedStruct* NextInChain;
    public delegate* unmanaged[Cdecl]<LoggingType, StringViewFFI, void*, void*, void> Callback;
    public void* Userdata1;
    public void* Userdata2;
}

public readonly unsafe partial struct DeviceHandle
{
    [DllImport("webgpu_dawn", EntryPoint = "wgpuDeviceSetLoggingCallback", CallingConvention = CallingConvention.Cdecl)]
    private static extern void DeviceSetLoggingCallback(DeviceHandle device, LoggingCallbackInfoFFI callbackInfo);

    /// <summary>Registers a Dawn device logging callback. Keep its userdata alive until Dawn stops calling it.</summary>
    public void SetLoggingCallback(LoggingCallbackInfoFFI callbackInfo) => DeviceSetLoggingCallback(this, callbackInfo);
}
