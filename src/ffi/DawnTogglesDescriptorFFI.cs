using System.Text;
using WebGpuSharp.Marshalling;

namespace WebGpuSharp.FFI;

/// <summary>Dawn extension that enables or disables named toggles.</summary>
public unsafe struct DawnTogglesDescriptorFFI
{
    /// <summary>Chain link with type <see cref="SType.DawnTogglesDescriptor"/>.</summary>
    public ChainedStruct Chain;
    /// <summary>Number of entries in <see cref="EnabledToggles"/>.</summary>
    public nuint EnabledToggleCount;
    /// <summary>Array of null-terminated UTF-8 names to enable.</summary>
    public byte** EnabledToggles;
    /// <summary>Number of entries in <see cref="DisabledToggles"/>.</summary>
    public nuint DisabledToggleCount;
    /// <summary>Array of null-terminated UTF-8 names to disable.</summary>
    public byte** DisabledToggles;

    internal DawnTogglesDescriptorFFI(ReadOnlySpan<string> enabled, ReadOnlySpan<string> disabled,
        WebGpuAllocatorHandle allocator)
    {
        Chain = new ChainedStruct { SType = SType.DawnTogglesDescriptor };
        EnabledToggleCount = (nuint)enabled.Length;
        EnabledToggles = MarshalNames(enabled, allocator);
        DisabledToggleCount = (nuint)disabled.Length;
        DisabledToggles = MarshalNames(disabled, allocator);
    }

    private static byte** MarshalNames(ReadOnlySpan<string> names, WebGpuAllocatorHandle allocator)
    {
        if (names.IsEmpty)
        {
            return null;
        }

        var pointers = (byte**)allocator.Alloc<nint>((nuint)names.Length);
        for (int i = 0; i < names.Length; i++)
        {
            string name = names[i];
            ArgumentNullException.ThrowIfNull(name);
            if (name.Contains('\0'))
            {
                throw new ArgumentException("Dawn toggle names cannot contain a null character.", nameof(names));
            }

            var utf8 = allocator.AllocAsSpan<byte>(checked(Encoding.UTF8.GetByteCount(name) + 1));
            int length = Encoding.UTF8.GetBytes(name, utf8);
            utf8[length] = 0;
            // The allocator owns this unmanaged buffer through the native call.
            pointers[i] = (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref utf8[0]);
        }

        return pointers;
    }
}
