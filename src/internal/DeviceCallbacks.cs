using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WebGpuSharp.FFI;
using static WebGpuSharp.Marshalling.WebGPUMarshal;

namespace WebGpuSharp.Internal;

internal sealed unsafe class DeviceCallbacks
{
    private readonly Action<DeviceLostReason, ReadOnlySpan<byte>>? _lost;
    private volatile Action<ErrorType, ReadOnlySpan<byte>>? _error;
    private volatile Action<LoggingType, ReadOnlySpan<byte>>? _log;
    private void* _userData;
    private bool _loggingInstalled;

    internal DeviceCallbacks(Action<DeviceLostReason, ReadOnlySpan<byte>>? lost,
        Action<ErrorType, ReadOnlySpan<byte>>? error)
    {
        _lost = lost;
        _error = error;
        // A callback may capture the Device. The native reference must not keep that ownership cycle alive.
        _userData = AllocUserData(new WeakReference<DeviceCallbacks>(this));
    }

    internal DeviceLostCallbackInfoFFI LostInfo => new()
    {
        Mode = CallbackMode.AllowSpontaneous,
        Callback = &OnLost,
        Userdata1 = _userData,
    };

    internal UncapturedErrorCallbackInfoFFI ErrorInfo => new()
    {
        Callback = &OnError,
        Userdata1 = _userData,
    };

    internal void SetLoggingCallback(DeviceHandle device, Action<LoggingType, ReadOnlySpan<byte>>? callback)
    {
        if (_userData == null)
        {
            throw new InvalidOperationException("The device has been lost.");
        }

        if (callback != null && !_loggingInstalled)
        {
            device.SetLoggingCallback(new LoggingCallbackInfoFFI { Callback = &OnLog, Userdata1 = _userData });
            _loggingInstalled = true;
        }

        _log = callback;
    }

    internal void CancelRegistration()
    {
        FreeUserData(_userData);
        _userData = null;
    }

    internal void ReleaseManagedCallbacks()
    {
        _log = null;
        _error = null;
    }

    private static DeviceCallbacks? GetCallbacks(void* userData) =>
        GetObjectFromUserData(userData) is WeakReference<DeviceCallbacks> weak && weak.TryGetTarget(out var callbacks)
            ? callbacks : null;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnLost(DeviceHandle* _, DeviceLostReason reason, StringViewFFI message, void* userData, void* unused)
    {
        try
        {
            if (GetCallbacks(userData) is { } callbacks)
            {
                lock (callbacks)
                {
                    callbacks.ReleaseManagedCallbacks();
                    callbacks._userData = null;
                }
                Dispatch(callbacks._lost, reason, message);
            }
        }
        catch (Exception exception)
        {
            Trace.TraceError("WebGPU device loss callback: {0}", exception);
        }
        finally
        {
            // Dawn clears and drains the logging and error callbacks before invoking the loss callback.
            FreeUserData(userData);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnError(DeviceHandle* _, ErrorType type, StringViewFFI message, void* userData, void* unused) =>
        DispatchError(type, message, userData);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnLog(LoggingType type, StringViewFFI message, void* userData, void* unused)
    {
        try
        {
            Dispatch(GetCallbacks(userData)?._log, type, message);
        }
        catch (Exception exception)
        {
            Trace.TraceError("WebGPU logging callback: {0}", exception);
        }
    }

    private static void DispatchError(ErrorType type, StringViewFFI message, void* userData)
    {
        try
        {
            Dispatch(GetCallbacks(userData)?._error, type, message);
        }
        catch (Exception exception)
        {
            Trace.TraceError("WebGPU error callback: {0}", exception);
        }
    }

    private static void Dispatch<T>(Action<T, ReadOnlySpan<byte>>? callback, T type, StringViewFFI message)
    {
        if (callback == null)
        {
            return;
        }

        ThreadPool.UnsafeQueueUserWorkItem(static item =>
        {
            try
            {
                item.callback(item.type, item.message);
            }
            catch (Exception exception)
            {
                Trace.TraceError("WebGPU callback failed: {0}", exception);
            }
        }, (callback, type, message: message.AsSpan().ToArray()), preferLocal: false);
    }
}
