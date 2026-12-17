using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Defines helper methods for a generic <see cref="ReadOnlyPoolableSegment{T}"/>
/// </summary>
[method: Obsolete("Using non-generic ReadOnlyPoolableMemory is incorrect! This struct is provided only to expose some helper methods.", true)]
public readonly ref struct ReadOnlyPoolableSegment()
{
    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <see cref="MemoryPool{T}.Shared"/>,
    /// and fills it with items from <paramref name="span"/>.
    /// </summary>
    /// <inheritdoc cref="From{T}(T[], MemoryPool{T})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(ReadOnlySpan<T> span) => From(span, MemoryPool<T>.Shared);

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="span"/>
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="span"/> holds.</typeparam>
    /// <param name="span">Array to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(ReadOnlySpan<T> span, MemoryPool<T> pool)
    {
        var owner = pool.Rent(span.Length);
        span.CopyTo(owner.Memory.Span);
        return new(0, span.Length, uncheckedOwner: owner);
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <see cref="MemoryPool{T}.Shared"/>,
    /// and fills it with items from <paramref name="array"/>.
    /// </summary>
    /// <inheritdoc cref="From{T}(T[], MemoryPool{T})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(T[] array) => From(array, MemoryPool<T>.Shared);

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="array"/>
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="array">Array to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(T[] array, MemoryPool<T> pool)
    {
        var owner = pool.Rent(array.Length);
        array.CopyTo(owner.Memory.Span);
        return new(0, array.Length, uncheckedOwner: owner);
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <see cref="MemoryPool{T}.Shared"/>,
    /// and fills it with items from <paramref name="list"/>.
    /// </summary>
    /// <inheritdoc cref="From{T}(List{T}, MemoryPool{T})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(List<T> list) => From(list, MemoryPool<T>.Shared);

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="list"/>
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="list">List to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(List<T> list, MemoryPool<T> pool)
    {
        int count = list.Count;
        var owner = pool.Rent(count);
        list.CopyTo(owner.Memory.Span);
        return new(0, count, uncheckedOwner: owner);
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <see cref="MemoryPool{T}.Shared"/>,
    /// and fills it with items from <paramref name="set"/>
    /// </summary>
    /// <inheritdoc cref="From{T}(HashSet{T}, MemoryPool{T})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(HashSet<T> set) => From(set, MemoryPool<T>.Shared);

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="set"/>.
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="set">Set to copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(HashSet<T> set, MemoryPool<T> pool)
    {
        int count = set.Count;
        var owner = pool.Rent(count);
        int head = 0;
        var span = owner.Memory.Span;
        foreach (var item in set)
            span[head++] = item;
        return new(0, count, uncheckedOwner: owner);
    }

    /// <summary>
    /// Storage for a temporary array, used for copying data from data sets with no defined length.
    /// </summary>
    /// <remarks>
    /// Implementation allows for thread-safety and for GC to collect the list when unused.
    /// </remarks>
    static class UnsafeThreadStaticList<T>
    {
        [ThreadStatic] public static List<T>? List;
    }

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <see cref="MemoryPool{T}.Shared"/>,
    /// and fills it with items from <paramref name="set"/>
    /// </summary>
    /// <inheritdoc cref="From{T}(IEnumerable{T}, MemoryPool{T})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> From<T>(IEnumerable<T> enumerable) => From(enumerable, MemoryPool<T>.Shared);

    /// <summary>
    /// Allocates <see cref="PoolableSegment{T}"/> from <paramref name="pool"/>,
    /// and fills it with items from <paramref name="enumerable"/>.
    /// </summary>
    /// <typeparam name="T">Item type of all the items the <paramref name="array"/> holds.</typeparam>
    /// <param name="enumerable">Enumerable to enumerate over and copy.</param>
    /// <param name="pool">Pool from which to allocate the temporary memory.</param>
    /// <returns><see cref="IDisposable"/> <see cref="PoolableSegment{T}"/>, wrapping around a <see cref="IMemoryOwner{T}"/>.</returns>
    public static ReadOnlyPoolableSegment<T> From<T>(IEnumerable<T> enumerable, MemoryPool<T> pool)
    {
        var list = UnsafeThreadStaticList<T>.List ??= [];
        list.AddRange(enumerable);
        return From(list, pool);
    }
}
