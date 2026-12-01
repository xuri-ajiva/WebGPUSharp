using System.Runtime.CompilerServices;
using WebGpuSharp.FFI;

namespace WebGpuSharp.Internal;

/// <summary>
/// Base of every wrapper that owns one reference to a native WebGPU object. <see cref="Dispose"/> releases that
/// reference deterministically; an undisposed wrapper is released by its finalizer and reported through
/// <see cref="WebGpuSafeHandle.TryDequeueLeak"/>.
/// </summary>
public abstract class WebGPUManagedHandleBase<THandle> :
    IDisposable,
    IEquatable<WebGPUManagedHandleBase<THandle>>,
    IEquatable<THandle>
    where THandle : unmanaged, IEquatable<THandle>, IWebGpuHandle<THandle>
{
    private readonly WebGpuSafeHandle<THandle> _safeHandle;

    // Equality and hashing use the address the wrapper was created with, so they stay stable after Dispose clears
    // the live handle. Dictionaries keyed by a wrapper keep working while the owner disposes its entries.
    private readonly THandle _identity;
    private int _disposed;

    protected THandle Handle
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var handle = _safeHandle.Handle;
            if (THandle.IsNull(handle))
            {
                ThrowDisposed();
            }

            return handle;
        }
    }

    protected WebGPUManagedHandleBase(THandle handle)
    {
        _identity = handle;
        _safeHandle = new WebGpuSafeHandle<THandle>(handle);
    }

    /// <summary>True once <see cref="Dispose"/> has run. Using a disposed wrapper throws <see cref="ObjectDisposedException"/>.</summary>
    public bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    /// <summary>
    /// Releases this wrapper's reference. The native object lives on while other references exist (for example a
    /// bind group referencing a texture view), and Dawn defers freeing GPU memory until submitted work is done.
    /// Buffers and textures additionally have <c>Destroy</c> to free their memory regardless of references.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        DisposeOwnedResources();
        _safeHandle.Dispose();
    }

    /// <summary>Releases managed state that depends on the native object; runs once, before the handle is released.</summary>
    protected virtual void DisposeOwnedResources()
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal THandle GetHandle()
    {
        return Handle;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(WebGPUManagedHandleBase<THandle>? other)
    {
        return other != null && _identity.Equals(other._identity);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(THandle other)
    {
        return _identity.Equals(other);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(WebGPUManagedHandleBase<THandle>? left, WebGPUManagedHandleBase<THandle>? right) =>
        ReferenceEquals(left, right) || (left?.Equals(right) ?? false);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(WebGPUManagedHandleBase<THandle>? left, WebGPUManagedHandleBase<THandle>? right) =>
        !(left == right);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        if (obj is WebGPUManagedHandleBase<THandle> other)
        {
            return Equals(other);
        }

        return false;
    }

    public override int GetHashCode()
    {
        return _identity.GetHashCode();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void ThrowDisposed() => throw new ObjectDisposedException(GetType().Name);
}
