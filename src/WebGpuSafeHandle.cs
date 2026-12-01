using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using WebGpuSharp.FFI;

namespace WebGpuSharp;

public sealed class WebGpuSafeHandle<THandle> : WebGpuSafeHandle
    where THandle : unmanaged, IWebGpuHandle<THandle>
{
    private THandle _handle;
    private readonly string? _allocationStackTrace;

    public WebGpuSafeHandle(THandle handle)
    {
        _handle = handle;
        _allocationStackTrace = TrackAllocations ? new StackTrace(1, false).ToString() : null;
        IncrementTotalActiveHandles();
        WebGpuSafeHandleCountStore<THandle>.IncrementActiveHandles();
    }

    public THandle Handle
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _handle;
    }

    ~WebGpuSafeHandle()
    {
        var address = THandle.AsPointer(ref _handle);
        if (TryDispose())
        {
            ReportLeak(new WebGpuLeak(typeof(THandle), address, _allocationStackTrace));
        }
    }

    private bool TryDispose()
    {
        var handleValue = Interlocked.Exchange(ref THandle.AsPointer(ref _handle), UIntPtr.Zero);
        if (handleValue != UIntPtr.Zero)
        {
            THandle.Release(THandle.UnsafeFromPointer(handleValue));
            DecrementTotalActiveHandles();
            WebGpuSafeHandleCountStore<THandle>.DecrementActiveHandles();
            return true;
        }

        return false;
    }

    public override void Dispose()
    {
        if (TryDispose())
        {
            GC.SuppressFinalize(this);
        }
    }
}

/// <summary>A wrapper that was released by the finalizer instead of being disposed.</summary>
/// <param name="HandleType">The native handle type, for example <c>BufferHandle</c>.</param>
/// <param name="Address">The native object address, for matching against debugger or Dawn output.</param>
/// <param name="AllocationStackTrace">Where the wrapper was created, when <see cref="WebGpuSafeHandle.TrackAllocations"/> was on.</param>
public readonly record struct WebGpuLeak(Type HandleType, nuint Address, string? AllocationStackTrace);

public abstract class WebGpuSafeHandle : IDisposable
{
    private const int MaxQueuedLeaks = 1024;
    private static readonly ConcurrentQueue<WebGpuLeak> _leaks = new();
    private static long _leakCount;

    protected static class WebGpuSafeHandleCountStore<THandle>
    {
        private static ulong _totalActiveHandles = 0;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong GetActiveHandles() => _totalActiveHandles;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void IncrementActiveHandles() => Interlocked.Increment(ref _totalActiveHandles);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DecrementActiveHandles() => Interlocked.Decrement(ref _totalActiveHandles);
    }

    private static ulong _totalActiveHandles = 0;

    /// <summary>
    /// Captures a stack trace for every wrapper created while this is on, so leak reports say where the leaked object
    /// came from. Costly; meant for debug runs.
    /// </summary>
    public static bool TrackAllocations { get; set; }

    /// <summary>Total wrappers released by a finalizer since startup, including reports dropped from the queue.</summary>
    public static long LeakCount => Interlocked.Read(ref _leakCount);

    /// <summary>
    /// Takes the next leak report. Reports are queued from the finalizer thread and never call user code there;
    /// the owner of the render loop drains them, for example once per frame. At most 1024 reports are kept.
    /// </summary>
    public static bool TryDequeueLeak(out WebGpuLeak leak) => _leaks.TryDequeue(out leak);

    private protected static void ReportLeak(WebGpuLeak leak)
    {
        Interlocked.Increment(ref _leakCount);
        if (_leaks.Count < MaxQueuedLeaks)
        {
            _leaks.Enqueue(leak);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong GetTotalActiveHandles() => _totalActiveHandles;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong GetActiveHandles<THandle>()
            where THandle : unmanaged, IWebGpuHandle<THandle>
            => WebGpuSafeHandleCountStore<THandle>.GetActiveHandles();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void IncrementTotalActiveHandles() => Interlocked.Increment(ref _totalActiveHandles);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void DecrementTotalActiveHandles() => Interlocked.Decrement(ref _totalActiveHandles);

    internal WebGpuSafeHandle() { }
    public abstract void Dispose();
}
