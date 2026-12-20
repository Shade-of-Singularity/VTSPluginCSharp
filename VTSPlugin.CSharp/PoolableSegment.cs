using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Defines helper methods for a generic <see cref="PoolableSegment{T}"/>
/// </summary>
[method: Obsolete("Using non-generic PoolableMemory is incorrect! This struct is provided only to expose some helper methods.", true)]
public readonly ref struct PoolableSegment()
{
    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="span"/>
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="span"/> holds.</typeparam>
    /// <param name="span">Array to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableSegment<T> From<T>(ReadOnlySpan<T> span)
    {
        var rented = ArrayPool<T>.Shared.Rent(span.Length);
        span.CopyTo(rented);
        return new(0, span.Length, uncheckedArray: rented);
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="array"/>
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="array">Array to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableSegment<T> From<T>(T[] array)
    {
        var rented = ArrayPool<T>.Shared.Rent(array.Length);
        Array.Copy(array, rented, array.Length);
        return new(0, array.Length, uncheckedArray: rented);
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="list"/>
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="list">List to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableSegment<T> From<T>(List<T> list)
    {
        int count = list.Count;
        var rented = ArrayPool<T>.Shared.Rent(count);
        list.CopyTo(rented);
        return new(0, count, uncheckedArray: rented);
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="set"/>.
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="set">Set to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableSegment<T> From<T>(HashSet<T> set)
    {
        int count = set.Count;
        var rented = ArrayPool<T>.Shared.Rent(count);
        set.CopyTo(rented);
        return new(0, count, uncheckedArray: rented);
    }

    /// <summary>
    /// Storage for a temporary array, used for copying data from data sets with no defined length.
    /// </summary>
    /// <remarks>
    /// Implementation allows for thread-safety and for GC to collect the list when unused.
    /// </remarks>
    internal static class UnsafeThreadStaticList<T>
    {
        [ThreadStatic] public static List<T>? List;
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="enumerable"/>.
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="enumerable">Enumerable to enumerate over and copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    public static PoolableSegment<T> From<T>(IEnumerable<T> enumerable)
    {
        var list = UnsafeThreadStaticList<T>.List ??= [];
        list.AddRange(enumerable);
        return From(list);
    }
}
