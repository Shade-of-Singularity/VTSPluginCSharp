using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Stack-based buffer writer for arbitrary data.
/// Functions similarly to a list, but is backed by an array retrieved from <see cref="ArrayPool{T}.Shared"/>.
/// </summary>
/// <remarks>
/// Creates <see cref="PoolableBuffer{T}"/> using a provided <paramref name="poolableArray"/> to start with.
/// Automatically clears elements if <see cref="RuntimeHelpers.IsReferenceOrContainsReferences{T}"/> returns <see langword="true"/>.
/// TODO: Add unit test methods for all the functions.
/// </remarks>
/// <param name="poolableArray">Array, previously pooled from <see cref="ArrayPool{T}.Shared"/>.</param>
public partial struct PoolableBuffer<T>(T[]? poolableArray) : IDisposable
{
    /// <summary>
    /// Whether underlying array should be cleared whenever returned back to the pool.
    /// </summary>
    static readonly bool ClearOnReturn = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
    /// <summary>
    /// <see cref="System.Range"/>, describing everything written to the buffer by all writers.
    /// </summary>
    public readonly LengthRange Range
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(0, count);
    }
    /// <summary>
    /// <see cref="System.Range"/>, describing everything written to the buffer since manually set <see cref="Tracker"/> position.
    /// </summary>
    public readonly LengthRange TrackedRange
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(tracker, count - tracker);
    }
    /// <summary>
    /// Location at which manually set tracker is located.
    /// </summary>
    public readonly int Tracker => tracker;
    /// <summary>
    /// <see cref="Span{T}"/>, describing all written <typeparamref name="T"/> items.
    /// </summary>
    public readonly Span<T> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.AsSpan(0, count) : [];
    }
    /// <summary>
    /// <see cref="Span{T}"/>, describing the entire underlying array.
    /// </summary>
    public readonly Span<T> FullSpan
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.AsSpan() : [];
    }
    /// <summary>
    /// <see cref="Span{T}"/>, describing all unused array cells.
    /// </summary>
    /// <remarks>
    /// Remaining <see cref="Span{T}"/> will contain garbage data, unless <see cref="clearOnReturn"/> was set to <see langword="true"/>.
    /// </remarks>
    public readonly Span<T> RemainingSpan
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.AsSpan(count) : [];
    }
    /// <summary>
    /// Capacity of the underlying buffer.
    /// </summary>
    public readonly int Capacity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.Length : 0;
    }
    /// <summary>
    /// Amount of items, written to the buffer.
    /// </summary>
    public readonly int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => count;
    }
    /// <summary>
    /// Whether the <see cref="PoolableBuffer{T}"/> is empty or not.
    /// </summary>
    public readonly bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => count == 0;
    }

    /// <summary>
    /// Pooled array on which this <see cref="PoolableBuffer{T}"/> operates.
    /// </summary>
    internal T[]? array = poolableArray;
    /// <summary>
    /// Total amount of items, stored in the <see cref="array"/> so far.
    /// </summary>
    /// <remarks>
    /// <see cref="Writer"/>s also update this value.
    /// </remarks>
    internal int count;
    /// <summary>
    /// Current version of the buffer.
    /// It's modified on all changes made directly to the <see cref="PoolableBuffer{T}"/>, and on <see cref="Writer"/> creation.
    /// </summary>
    internal int tracker;

    /// <inheritdoc/>
    public void Dispose()
    {
        if (array is not null)
        {
            ArrayPool<T>.Shared.Return(array, ClearOnReturn);
            array = null;
            count = 0;
            tracker = 0;
        }
    }

    /// <summary>
    /// Swaps a given <paramref name="at"/> range for a new <paramref name="values"/> range.
    /// </summary>
    /// <remarks>
    /// This, however, will invalidate all other <see cref="System.Range"/>s, created previously.
    /// They will all have to be updated by a delta value, returned by this method.
    /// </remarks>
    /// <param name="at"></param>
    /// <param name="values"></param>
    /// <returns>Delta between length of <paramref name="values"/>, and a range, described by <paramref name="at"/>.</returns>
    public int Swap(LengthRange at, ReadOnlySpan<T> values)
    {
        if (at.Length > count)
        {
            throw new ArgumentOutOfRangeException(nameof(at), "LengthRange is larger than the buffer items count!");
        }

        if (array is null) // Count is at least 1 here, due to previous check.
        {
            EnsureCapacity(values.Length);
            values.CopyTo(array);
            return values.Length;
        }

        int delta = values.Length - at.Length;
        int after = at.Start + at.Length;
        if (delta > 0)
        {
            // Moves head in-front first.
            EnsureCapacity(count + delta);
            Array.Copy(array, after, array, after + delta, count - after);
        }
        else if (delta < 0)
        {
            Array.Copy(array, after, array, after + delta, count - after);
            if (ClearOnReturn) // Clears some left-over elements.
                Array.Clear(array, after, count - after);
        }
        // Still copies, even if length range and values length is the same.
        values.CopyTo(array.AsSpan(at.Start));
        count += delta;
        return delta;
    }

    /// <summary>
    /// Adds new item to the end of the buffer.
    /// </summary>
    /// <remarks>
    /// Invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    public void Push(scoped in T item)
    {
        EnsureCapacity(count + 1);
        array[count] = item;
        count++;
    }

    /// <summary>
    /// Tries to peek a last added item, if there is any.
    /// </summary>
    public readonly bool TryPeek([NotNullWhen(true)] out T? item)
    {
        if (array is null || count <= 0)
        {
            item = default;
            return false;
        }

        item = array[count - 1]!;
        return true;
    }

    /// <summary>
    /// Peeks a last added item.
    /// </summary>
    /// <exception cref="InvalidOperationException"><see cref="PoolableBuffer{T}"/> stores no items.</exception>
    public readonly T Peek()
    {
        if (array is null || count <= 0)
            throw new InvalidOperationException("No items to peek.");

        return array[count - 1];
    }

    /// <summary>
    /// Tries to retrieve and remove the last item from the buffer.
    /// </summary>
    /// <remarks>
    /// On success, invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    public bool TryPop([NotNullWhen(true)] out T? item)
    {
        if (array is null || count <= 0)
        {
            item = default;
            return false;
        }

        count--; // Subtract prematurely, to make count into the index.
        tracker = Math.Min(tracker, Count);
        item = array[count]!;
        return true;
    }

    /// <summary>
    /// Retrieves and removes the last item from a buffer.
    /// </summary>
    /// <remarks>
    /// Invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    public T Pop()
    {
        if (array is null || count <= 0)
            throw new InvalidOperationException("Nothing more to pop.");

        count--; // Subtract prematurely, to make count into the index.
        tracker = Math.Min(tracker, Count);
        return array[count];
    }

    /// <summary>
    /// Moves tracker to current position.
    /// </summary>
    public void Track() => tracker = count;

    /// <summary>
    /// Creates custom span from this buffer.
    /// </summary>
    /// <remarks>
    /// Use <see cref="EnsureCapacity(int)"/> first, if you need to allocate this specific amount.
    /// Or use <see cref="RemainingSpan"/> to get a readable segment instead.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Span<T> AsSpan(LengthRange range) => array.AsSpan(range.Start, range.Length);

    /// <summary>
    /// Creates custom span from this buffer.
    /// </summary>
    /// <remarks>
    /// Use <see cref="EnsureCapacity(int)"/> first, if you need to allocate this specific amount.
    /// Or use <see cref="RemainingSpan"/> to get a readable segment instead.
    /// </remarks>
    public readonly Span<T> AsSpan(int start, int length) => array.AsSpan(start, length);

    /// <summary>
    /// Ensures that <see cref="PoolableBuffer{T}"/> has at least a given <paramref name="capacity"/>.
    /// </summary>
    /// <remarks>
    /// On success, invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    /// <param name="capacity">Amount of items to ensure this <see cref="PoolableBuffer{T}"/> can hold.</param>
    /// <returns>
    /// <see langword="true"/> - if underlying buffer were resized.
    /// <see langword="false"/> - otherwise.
    /// </returns>
    [MemberNotNull(nameof(array))]
    public bool EnsureCapacity(int capacity)
    {
        if (array is null)
        {
            array = ArrayPool<T>.Shared.Rent(BitwiseHelpers.RoundUpToPoT(Math.Max(2, capacity)));
            return true;
        }

        if (capacity > array.Length)
        {
            var tmp = ArrayPool<T>.Shared.Rent(minimumLength: BitwiseHelpers.RoundUpToPoT(capacity));
            Array.Copy(array, 0, tmp, 0, count);
            array = tmp;
            ArrayPool<T>.Shared.Return(array, ClearOnReturn);
            return true;
        }

        return false;
    }
}
