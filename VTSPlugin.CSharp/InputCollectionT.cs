using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Stack-only memory-optimized 24B data type for inputting collection into API methods.
/// </summary>
/// <remarks>
/// Use helpers from non-generic <see cref="InputCollection"/> declaration to get an instance of this collection.
/// </remarks>
[CollectionBuilder(typeof(InputCollectionBuilder), nameof(InputCollectionBuilder.Create))]
public ref struct InputCollection<T> : IDisposable
{
    /// <summary>
    /// Whether input collection only works with stack-only data.
    /// This means that when converting <see cref="InputCollection{T}"/> into <see cref="PoolableSegment{T}"/>,
    ///  a temporary array will be needed to be allocated.
    /// </summary>
    public readonly bool IsStackOnly => array is null;
    /// <summary>
    /// Length of the collection.
    /// </summary>
    public readonly int Length => Span.Length;
    /// <summary>
    /// Whether the collection is empty.
    /// </summary>
    public readonly bool IsEmpty => Span.IsEmpty;
    /// <summary>
    /// Span, describing this collection.
    /// </summary>
    public readonly ReadOnlySpan<T> Span => span;
    private ReadOnlySpan<T> span;
    private T[]? array;

    /// <summary>
    /// Constructs collection from stack-only span.
    /// </summary>
    /// <remarks>
    /// An array will not be allocated to store its values, unless <see cref="ToSegment"/> is used.
    /// </remarks>
    public InputCollection(ReadOnlySpan<T> span)
    {
        this.span = span;
        array = null;
    }
    /// <summary>
    /// Builds <see cref="InputCollection{T}"/> from an array.
    /// </summary>
    /// <remarks>
    /// Is is assumed that <paramref name="rentedArray"/> is retrieved from <see cref="ArrayPool{T}.Shared"/>!
    /// Do NOT pass-in the array if you are uncertain about it!
    /// </remarks>
    /// <param name="rentedArray">Array, rented from <see cref="ArrayPool{T}.Shared"/>.</param>
    internal InputCollection(int start, int length, T[] rentedArray)
    {
        span = rentedArray.AsSpan(start, length);
        array = rentedArray;
    }

    /// <summary>
    /// Converts this <see cref="InputCollection{T}"/> into a <see cref="PoolableSegment{T}"/>.
    /// </summary>
    /// <remarks>
    /// For safety, input collection will be reset after this method returns.
    /// This means that <see cref="Span"/> will no longer be valid.
    /// On the flip-side, calling <see cref="Dispose"/> will no longer be needed.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PoolableSegment<T> ToSegment()
    {
        if (array is not null)
        {
            var a = array;
            array = null;
            span = default;
            return new(0, span.Length, a);
        }
        else
        {
            var s = span;
            span = default;
            return PoolableSegment.From(s);
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        span = default;
        if (array is not null)
        {
            ArrayPool<T>.Shared.Return(array, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<T>());
            array = null;
        }
    }

    /// <summary>
    /// Wraps <see cref="InputCollection{T}"/> around a <paramref name="rentedArray"/> instance.
    /// </summary>
    /// <remarks>
    /// This is unsafe, because <paramref name="rentedArray"/> is assumed to be from <see cref="ArrayPool{T}.Shared"/>!
    /// If it's not - it might lead to undefined behaviour.
    /// Only use this method in cases where you explicitly know where you <paramref name="rentedArray"/> comes from!
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InputCollection<T> UnsafeFrom(T[] rentedArray, int start, int length) => new(start, length, rentedArray);

    /// <summary>
    /// Converts a <see cref="ReadOnlySpan{T}"/> into a <see cref="InputCollection{T}"/> directly and efficiently.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator InputCollection<T>(ReadOnlySpan<T> span) => new(span);

    /// <summary>
    /// Converts a <see cref="ReadOnlySpan{T}"/> into a <see cref="InputCollection{T}"/> directly and efficiently.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlySpan<T>(InputCollection<T> collection) => collection.span;
}