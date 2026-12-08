using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// A picture plane's values compared and searched as the bits that hold them, which the processor does many at a time.
/// Every plane's value (a pixel, a recolour region, a blend) is a plain value whose equality is its bits being the same,
/// and whose empty value is all bits clear; compared one by one through its own equality, a run of them is many times
/// slower, and the planes are compared many millions of times.
/// </summary>
internal static partial class PlaneBits
{
    /// <summary>Whether <paramref name="first"/> and <paramref name="second"/> hold the same values.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Same<T>(ReadOnlySpan<T> first, ReadOnlySpan<T> second) where T : unmanaged =>
        MemoryMarshal.AsBytes(first).SequenceEqual(MemoryMarshal.AsBytes(second));

    /// <summary>Whether <paramref name="run"/> holds any value other than the empty one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool AnyHeld<T>(ReadOnlySpan<T> run) where T : unmanaged =>
        MemoryMarshal.AsBytes(run).ContainsAnyExcept((byte)0);

    /// <summary>The first place in <paramref name="run"/> holding a value other than the empty one; -1 where none does.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int FirstHeld<T>(ReadOnlySpan<T> run) where T : unmanaged => Unsafe.SizeOf<T>() switch
    {
        1 => MemoryMarshal.Cast<T, byte>(run).IndexOfAnyExcept((byte)0),
        2 => MemoryMarshal.Cast<T, ushort>(run).IndexOfAnyExcept((ushort)0),
        4 => MemoryMarshal.Cast<T, uint>(run).IndexOfAnyExcept(0u),
        8 => MemoryMarshal.Cast<T, ulong>(run).IndexOfAnyExcept(0ul),
        _ => throw new NotSupportedException($"A plane's value is 1, 2, 4 or 8 bytes, not {Unsafe.SizeOf<T>()} as a {typeof(T)} is."),
    };

    /// <summary>The last place in <paramref name="run"/> holding a value other than the empty one; -1 where none does.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int LastHeld<T>(ReadOnlySpan<T> run) where T : unmanaged => Unsafe.SizeOf<T>() switch
    {
        1 => MemoryMarshal.Cast<T, byte>(run).LastIndexOfAnyExcept((byte)0),
        2 => MemoryMarshal.Cast<T, ushort>(run).LastIndexOfAnyExcept((ushort)0),
        4 => MemoryMarshal.Cast<T, uint>(run).LastIndexOfAnyExcept(0u),
        8 => MemoryMarshal.Cast<T, ulong>(run).LastIndexOfAnyExcept(0ul),
        _ => throw new NotSupportedException($"A plane's value is 1, 2, 4 or 8 bytes, not {Unsafe.SizeOf<T>()} as a {typeof(T)} is."),
    };
}
