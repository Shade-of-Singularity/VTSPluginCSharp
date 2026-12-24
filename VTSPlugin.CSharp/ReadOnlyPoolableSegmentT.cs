using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using VTSPlugin.Reflections;

namespace VTSPlugin;

/// <summary>
/// Wrapper around <see cref="IMemoryOwner{T}"/>, allowing to provide a specific memory range.
/// </summary>
/// <remarks>
/// Despite being read-only, if <typeparamref name="T"/> is a reference type - <see cref="Memory"/> will be cleared as well.
/// </remarks>
[CollectionBuilder(typeof(ReadOnlyPoolableSegmentBuilder), nameof(ReadOnlyPoolableSegmentBuilder.Create))]
public readonly struct ReadOnlyPoolableSegment<T> : IDisposable
{
    /// <summary>
    /// And empty readonly segment.
    /// </summary>
    public static readonly ReadOnlyPoolableSegment<T> Empty = default;
    /// <summary>
    /// Whether a segment this <see cref="PoolableSegment{T}"/> describes has a length of 0.
    /// </summary>
    public bool IsEmpty => count == 0;
    /// <summary>
    /// Amount of items this memory segment describes.
    /// </summary>
    public int Count => count;
    /// <summary>
    /// Memory segment this <see cref="PoolableSegment{T}"/> covers as <see cref="Memory{T}"/>.
    /// </summary>
    public ReadOnlyMemory<T> Memory => count > 0 ? array.AsMemory(start, count) : Memory<T>.Empty;
    /// <summary>
    /// Memory segment this <see cref="PoolableSegment{T}"/> covers as <see cref="Span{T}"/>.
    /// </summary>
    public ReadOnlySpan<T> Span => count > 0 ? array.AsSpan(start, count) : [];
    private readonly T[]? array;
    private readonly int start;
    private readonly int count;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="array"></param>
    /// <param name="start"></param>
    /// <param name="count"></param>
    /// <exception cref="ArgumentNullException"><paramref name="array"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="start"/> + <paramref name="count"/> is outside of <paramref name="array"/> bounds.</exception>
    public ReadOnlyPoolableSegment(T[] array, int start, int count)
    {
        if (array is null)
            ThrowArrayArgumentIsNull();

        if (array.Length < start + count)
            ThrowRangeIsOutOfArrayBounds();

        this.array = array;
        this.start = start;
        this.count = count;
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowArrayArgumentIsNull() => throw new ArgumentNullException("array");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowRangeIsOutOfArrayBounds() => throw new ArgumentException($"start + count is outside of the input array bounds!");

    /// <summary>
    /// Same as <see cref="ReadOnlyPoolableSegment{T}(T[], int, int)"/> .ctor, but avoids null and length checks.
    /// </summary>
    /// <remarks>
    /// Use only when you are 100% sure that <paramref name="start"/> + <paramref name="count"/> are within <paramref name="uncheckedArray"/>'s range.
    /// Otherwise, it might break some processes down the line.
    /// Example of such environment is helper methods from <see cref="PoolableSegment"/>.
    /// </remarks>
    /// <param name="start">Where in the <paramref name="uncheckedArray"/> the range starts.</param>
    /// <param name="count">How long this segment is.</param>
    internal ReadOnlyPoolableSegment(int start, int count, T[]? uncheckedArray)
    {
        array = uncheckedArray;
        this.start = start;
        this.count = count;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (array is not null)
        {
            if (IsReferenceOrContainsReferences<T>.Result)
                Array.Clear(array, start, count);
            ArrayPool<T>.Shared.Return(array);
        }
    }

    /// <inheritdoc/>
    public override string ToString() => $"{typeof(ReadOnlyPoolableSegment<T>).Name} [{count}]";

    /// <inheritdoc cref="Span{T}.Enumerator"/>
    public ReadOnlySpan<T>.Enumerator GetEnumerator() => array is not null
        ? new ReadOnlySpan<T>(array, start, count).GetEnumerator()
        : default;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(T[] array)
    {
        if (this.array is null) return;
        Array.Copy(this.array, start, array, 0, count);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(T[] array, int start)
    {
        if (this.array is null) return;
        Array.Copy(this.array, this.start, array, start, count);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(List<T> list)
    {
        if (array is null) return;
#if NET6_0_OR_GREATER
        list.AddRange(new ReadOnlySpan<T>(array, start, count));
#else
        list.AddRange(array, start, count);
#endif
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(HashSet<T> set)
    {
        if (array is null) return;
        for (int i = start; i < count; i++)
            set.Add(array[i]);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(ICollection<T> collection)
    {
        if (array is null) return;
        for (int i = start; i < count; i++)
            collection.Add(array[i]);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo<Y>(Y collection) where Y : struct, ICollection<T>
#if NET9_0_OR_GREATER
        , allows ref struct // Allows struct collections.
#endif
    {
        if (array is null) return;
        for (int i = start; i < count; i++)
            collection.Add(array[i]);
    }

    /// <summary>
    /// Same as <see cref="ReadOnlyPoolableSegment{T}(T[], int, int)"/> .ctor, but avoids null and length checks.
    /// </summary>
    /// <remarks>
    /// Use only when you are 100% sure that <paramref name="start"/> + <paramref name="count"/> are within <paramref name="uncheckedArray"/>'s range.
    /// Otherwise, it might break some processes down the line.
    /// Example of such environment is helper methods from <see cref="PoolableSegment"/>.
    /// </remarks>
    /// <param name="start">Where in the <paramref name="uncheckedArray"/> the range starts.</param>
    /// <param name="count">How long this segment is.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> UnsafeFrom(T[] uncheckedArray, int start, int count) => new(start, count, uncheckedArray);
}